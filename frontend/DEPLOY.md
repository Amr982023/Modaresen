# Deploy

## Frontend (Vercel, Hobby)

One command, from this folder:

    npx vercel deploy --prod --token "$VERCEL_TOKEN" --yes

- Framework preset: Next.js (also declared in vercel.json, so no dashboard setup is needed).
- No environment variables are required for the mock-data build. When the API is live, add:
  - `API_BASE_URL` (server-side only) - used by lib/teachers.ts when it talks to the .NET API.
  - `NEXT_PUBLIC_API_BASE_URL` (only if a browser-side call is ever added; today there is none).
- The app is fully server-rendered, so the API base URL must stay server-side: it is read in server
  components and never shipped to the client bundle.

## Backend (.NET 8)

    dotnet publish src/Modaresen.API -c Release -o ./publish

- Publish output is uploaded to the host (FTP/WebDeploy on MonsterASP).
- `ConnectionStrings:Default` and `Cors:AllowedOrigins` come from configuration, not code.
- `Cors:AllowedOrigins` must contain the deployed frontend origin exactly, e.g.
  `https://modaresen.vercel.app`.
