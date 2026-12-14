# AI Models Rules

A small web app to keep track of the rule/config files each AI coding model should review (for example `AGENTS.md`, `CLAUDE.md` and modular rules, skills and commands under `.claude/`). Each model has its own list of files, plus shared files that apply to all models.

## Overview

- **backend/** – ASP.NET Core (.NET 8) Web API with an in-memory EF Core store, Swagger and xUnit tests.
  - `GET /api/files` – all registered files
  - `GET /api/models/{modelId}/files` – files for one model (model-specific plus shared)
  - `GET|POST|PUT|DELETE /api/models/{modelId}/files[/{fileId}]` – manage entries
- **frontend/** – Angular app styled with Tailwind CSS. It shows the rules in a table and lets you add and edit entries.
- **progress-log/** – screenshots of the project's progress.

## Running

```bash
./run.sh          # or manually:
cd backend && dotnet run
cd frontend && npm install && ng serve
```

Status: work in progress. Duplicate detection when adding rules is not implemented yet.

## License

This project is free to use and fork for non-commercial purposes under the terms of the [LICENSE](LICENSE) (MIT License with Commons Clause). The Commons Clause prohibits selling the software, including offering it as a paid hosted, SaaS or support service, without a separate commercial license. For commercial inquiries, contact mgg.isco@gmail.com.
