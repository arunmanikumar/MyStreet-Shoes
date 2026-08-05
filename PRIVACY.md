# Privacy statement

This project contains no analytics SDKs, telemetry exporters, tracking pixels, remote logging clients, advertising code, ChatGPT/OpenAI integration, or execution-reporting code.

At runtime, the React application communicates only with the local API URL configured in `frontend/mystreet-ui/.env`. The API communicates only with the PostgreSQL connection configured in `backend/MyStreet.Api/appsettings.json`, which defaults to localhost.

Package restoration and Docker image setup may contact the normal npm, NuGet, and Docker registries. Those setup operations are controlled by the developer's local tools and are not application tracking.
