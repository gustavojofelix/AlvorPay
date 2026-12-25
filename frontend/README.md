# Frontend

This folder will hold the Nx workspace for the merchant and administration portal. It will use Angular 22 and is generated in Phase 8 of the [implementation tracker](../docs/IMPLEMENTATION_TRACKER.md). Confirm that the chosen Nx version supports Angular 22 first.

Generate it with Nx rather than by hand, then use this shape:

```text
frontend/
  apps/portal/            Shell, routing and configuration
  libs/<feature>/         Lazy-loaded features, such as transactions or merchants
  libs/shared/ui/         Design-system components and tokens
  libs/shared/api/        Typed API clients
  libs/shared/auth/       Authentication and route guards
```

Portuguese is the default language and English is supported from the start, so user-facing text goes through translation resources. The full rules are in sections 12 and 13 of [CLAUDE.md](../CLAUDE.md).
