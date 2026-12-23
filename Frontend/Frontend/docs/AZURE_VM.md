# Deploy on an Azure Ubuntu VM (Docker Compose + Caddy)

Result: `https://<your-domain>` serves KEME-CIMA. Caddy terminates HTTPS (free Let's Encrypt certificate, renewed
automatically) and forwards to the KEME-CIMA nginx container, which serves the app, proxies the API and rate-limits.
Only ports 80 and 443 are public; the app container is not exposed.

## Information needed
Docker Hub username and repository (public or private) · domain (or the free Azure name, step 1) · where the API runs
(external URL, or on this VM) · Facebook App ID (optional).

## 1. Azure portal
1. **Public IP**: VM → Networking → set the public IP to **Static**.
2. **Domain name**, either:
   - your own domain: create an **A record** pointing to the VM's public IP, or
   - Azure's free name: Public IP resource → Configuration → **DNS name label** (e.g. `keme-cima`). The domain becomes
     `keme-cima.<region>.cloudapp.azure.com`.
3. **Network security group** (VM → Networking → Add inbound port rule): allow **80** and **443** from Any. Keep **22 (SSH)**
   restricted to your own IP.

## 2. Install Docker on the VM
```bash
ssh <user>@<VM_IP>
git clone <your-repo-url> keme-cima        # or: scp the project zip and unzip it
cd keme-cima/deploy/azure-vm
sh install-docker.sh
newgrp docker                              # or log out and in
docker --version && docker compose version
```

## 3. Get the image
**Option A (recommended): build on your PC, push to Docker Hub, pull on the VM**
```bash
# on your PC, in the project folder
docker login
docker buildx build --platform linux/amd64 -t <DOCKERHUB_USER>/keme-cima:1.6.1 --push .
```
(Use `linux/arm64` if the VM is an Arm size such as Dpsv5.)

**Option B: build on the VM**: needs 2 GB+ RAM (a 1 GB B1s needs swap: `sudo fallocate -l 2G /swapfile && sudo chmod 600 /swapfile && sudo mkswap /swapfile && sudo swapon /swapfile`). Then use the extra file in step 5.

## 4. Configure
```bash
cd ~/keme-cima/deploy/azure-vm
cp .env.example .env
nano .env
```
Set `DOCKERHUB_USER`, `TAG`, `DOMAIN`, `API_UPSTREAM` and `API_UPSTREAM_HOST`:
| API location | `API_UPSTREAM` | `API_UPSTREAM_HOST` |
|---|---|---|
| External HTTPS (e.g. App Service) | `https://eyescene-api.azurewebsites.net` | `eyescene-api.azurewebsites.net` |
| Running on this VM, port 5000 | `http://host.docker.internal:5000` | `localhost` |
| Another container in the same compose | `http://<service-name>:<port>` | `<service-name>` |

No domain yet? Set `DOMAIN=:80` to test over plain HTTP on the VM's IP (Facebook login will not work without HTTPS).

## 5. Start
```bash
docker compose up -d                                                       # image from Docker Hub
# Option B instead:  docker compose -f docker-compose.yml -f docker-compose.build.yml up -d --build
docker compose ps
docker compose logs -f caddy           # watch the certificate being issued (first start, ~30 s)
```

## 6. Check
```bash
curl -I https://<DOMAIN>/healthz                                  # 200
curl -s https://<DOMAIN>/EyeSceneAPI/Genres/All | head -c 200     # JSON from your API
for i in $(seq 1 15); do curl -s -o /dev/null -w "%{http_code} " -X POST https://<DOMAIN>/EyeSceneAPI/Authentication/Login -d '{}'; done   # 429 appears: rate limit works
```
Open `https://<DOMAIN>` in the browser. The footer shows the build version.

## 7. Facebook login (optional)
Put the App ID in `.env` (`VITE_FACEBOOK_APP_ID`), run `docker compose up -d`, and in the Meta developer console add your
domain to the app's allowed domains / Facebook Login settings.

## 8. Operations
| Task | Command |
|---|---|
| Update to a new version | change `TAG` in `.env`, then `docker compose pull && docker compose up -d` |
| Change settings (API address, limits) | edit `.env`, then `docker compose up -d` |
| Logs | `docker compose logs -f web` / `caddy` |
| Restart / stop | `docker compose restart` / `docker compose down` |
| Start automatically after reboot | already set (`restart: unless-stopped`; Docker starts at boot) |

## 9. Troubleshooting
| Symptom | Fix |
|---|---|
| Browser cannot connect | NSG rules for 80/443 missing, or the VM firewall (`sudo ufw status`) blocks them. |
| Certificate not issued | DNS does not point to the VM yet, or port 80 is blocked (the challenge uses 80). See `docker compose logs caddy`. |
| 502 on API calls | Wrong `API_UPSTREAM`; test: `docker compose exec web wget -qO- "$API_UPSTREAM/EyeSceneAPI/Genres/All"`. For an API on the VM, make sure it listens on `0.0.0.0` (not only 127.0.0.1). |
| Rate limit hits too early | `TRUSTED_PROXY_CIDR` must cover Docker's network (already `172.16.0.0/12`). |
| `pull access denied` | Wrong `DOCKERHUB_USER`/`TAG`, or a private repo: run `docker login` on the VM. |
| Build runs out of memory (Option B) | Add swap (step 3) or use Option A. |

Prefer Kubernetes? The same image works with the manifests in `k8s/` (for example on a k3s single-node install);
see `docs/DEPLOYMENT.md`.
