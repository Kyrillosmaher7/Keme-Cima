#!/bin/sh
# Only needed when the Docker Hub repository is PRIVATE. Then uncomment imagePullSecrets in deployment.yaml.
kubectl -n keme-cima create secret docker-registry dockerhub-credentials \
  --docker-server=https://index.docker.io/v1/ \
  --docker-username="$DOCKERHUB_USERNAME" \
  --docker-password="$DOCKERHUB_TOKEN"
