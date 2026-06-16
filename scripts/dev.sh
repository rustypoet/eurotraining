#!/bin/sh
# scripts/dev.sh — EuroTraining Digital: pornire mediu de dezvoltare local
# Porneste baza de date PostgreSQL prin Docker Compose si asteapta pana
# cand healthcheck-ul trece, apoi afiseaza pasii urmatori.
# POSIX sh — compatibil bash, zsh, dash.

set -e

REPO_ROOT="$(cd "$(dirname "$0")/.." && pwd)"

echo "=== EuroTraining Digital — Dev Environment ==="
echo ""

# Verifica daca Docker este disponibil
if ! command -v docker >/dev/null 2>&1; then
  echo "EROARE: Docker nu este instalat sau nu se afla in PATH." >&2
  exit 1
fi

# Porneste serviciul db prin docker compose
echo "[1/3] Pornire PostgreSQL (docker compose up -d db)..."
docker compose -f "$REPO_ROOT/docker-compose.yml" up -d db

# Asteapta pana cand healthcheck-ul bazei de date trece (max 60 secunde)
echo "[2/3] Asteptare pana cand baza de date este gata (healthcheck)..."
ELAPSED=0
MAX_WAIT=60
until docker compose -f "$REPO_ROOT/docker-compose.yml" ps db | grep -q "healthy"; do
  if [ $ELAPSED -ge $MAX_WAIT ]; then
    echo ""
    echo "EROARE: Baza de date nu a pornit in ${MAX_WAIT}s. Verificati: docker compose logs db" >&2
    exit 1
  fi
  printf "."
  sleep 2
  ELAPSED=$((ELAPSED + 2))
done
echo ""
echo "  Baza de date este gata! (PostgreSQL 16 pe localhost:5433)"

# Afiseaza pasii urmatori
echo ""
echo "[3/3] Pasi urmatori:"
echo ""
echo "  Terminal 1 — Backend (.NET 9):"
echo "    cd backend/EuroTraining.Api"
echo "    dotnet run --launch-profile http"
echo "    -> Backend: http://localhost:5080"
echo "    -> Swagger:  http://localhost:5080/swagger"
echo "    (migrarea si seed-ul sunt aplicate automat la pornire)"
echo ""
echo "  Terminal 2 — Frontend (React + Vite):"
echo "    cd frontend"
echo "    npm install   # prima data sau dupa npm update"
echo "    npm run dev"
echo "    -> Frontend: http://localhost:5173"
echo ""
echo "  Credentiale admin:"
echo "    Email:  admin@eurotraining.ro"
echo "    Parola: Admin123!"
echo "    Panou:  http://localhost:5173/admin/login"
echo ""
echo "=== Succes! Mediul de dezvoltare este gata. ==="
