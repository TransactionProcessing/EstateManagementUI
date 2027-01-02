#!/usr/bin/env bash
set -euo pipefail

collect_coverage=false
if [[ "$GITHUB_EVENT_NAME" == "pull_request" || ( "$GITHUB_EVENT_NAME" == "push" && "$GITHUB_REF" == "refs/heads/main" ) ]]; then
  collect_coverage=true
fi
if [ "$collect_coverage" = true ]; then
  dotnet test --project "EstateManagementUI.BlazorServer.Tests/EstateManagementUI.BlazorServer.Tests.csproj" --configuration Release --no-build --results-directory TestResults/sonar --coverlet --coverlet-output-format opencover
  if ! find TestResults/sonar -type f -name 'coverage*.xml' -print -quit | grep -q .; then
    echo "OpenCover report was not generated" >&2
    exit 1
  fi
fi
