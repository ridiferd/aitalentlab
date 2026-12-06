#!/usr/bin/env bash
# macOS/Linux. Jalankan dengan:  source scripts/set-env.sh
# Isi cukup penyedia yang Anda pakai.

# Foundry Local (gratis, offline)
PORT=$(foundry service status 2>/dev/null | grep -oE '(127\.0\.0\.1|localhost):[0-9]+' | head -1 | cut -d: -f2)
export LOCAL_ENDPOINT="http://localhost:${PORT:-5273}/v1"
export LOCAL_MODEL="phi-4-mini"

# Gratis: Gemini API, GitHub Models, Groq
export GEMINI_API_KEY=""        # https://aistudio.google.com/apikey
export GITHUB_TOKEN=""          # PAT fine-grained, izin Models: read
export GROQ_API_KEY=""          # https://console.groq.com/keys

# Microsoft Foundry (cloud)
export FOUNDRY_ENDPOINT="https://NAMA-RESOURCE.openai.azure.com/openai/v1/"
export FOUNDRY_API_KEY=""
export FOUNDRY_DEPLOYMENT="gpt-4.1-mini"

echo "LOCAL_ENDPOINT=$LOCAL_ENDPOINT"
