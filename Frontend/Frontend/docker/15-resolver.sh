#!/bin/sh
# Writes the DNS resolver nginx uses to look up the API at request time.
# API_RESOLVER=auto (default) uses the container's own DNS server (the cluster DNS in Kubernetes, 127.0.0.11 in Docker).
set -eu
r="${API_RESOLVER:-auto}"
if [ "$r" = "auto" ]; then
  r=$(awk '/^nameserver/ { print $2; exit }' /etc/resolv.conf)
fi
if [ -z "$r" ]; then echo "15-resolver.sh: no DNS server found; set API_RESOLVER" >&2; exit 1; fi
case "$r" in
  \[*) ;;                 # already bracketed IPv6
  *:*) r="[$r]" ;;        # bare IPv6 address
esac
echo "resolver $r valid=30s ipv6=off;" > /etc/nginx/conf.d/resolver.inc
echo "resolver set to $r"
