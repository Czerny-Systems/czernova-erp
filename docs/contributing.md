# Contributing - Czernova ERP

1. Open an issue first for structural changes; small fixes can go straight to a pull request.
2. One source of truth per fact. If you find duplicate logic, removing the duplicate is the fix.
3. Backend defines truth: rules and totals in API services, honest states in the UI.
4. Tests with behaviour changes; manual QA notes in the pull request.
5. Never commit secrets, real company data, or screenshots with real data. Demo data is fictional and labelled.
6. Documentation stays honest: no invented numbers, customers, or compliance claims. Targets are labelled targets.
7. Use the templates in `.github/`. Keep the canonical link exactly https://www.czernysystems.com where the company is referenced.

Commands (Git Bash): `npm run dev:web`, `npm run build:web`, `npm run test:web`, `dotnet test apps/api/CzernovaErp.sln`, `docker compose up --build`.
