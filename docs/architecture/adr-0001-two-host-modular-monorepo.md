# ADR-0001: Two-Host Modular Monorepo

- **Status:** Accepted
- **Date:** 2026-09-06
- **Development-plan step:** DP-0041

## Context

EzduCms needs independently owned features without introducing the deployment and operational cost of microservices or separately deployed frontends. The existing solution already contains `src/Api`, `src/Framework`, `src/Core/Admin`, and `src/Core/Blog`. The product owner has directed that the two existing Core projects remain in their current locations.

## Decision

EzduCms will use one modular monorepo with two application hosts:

1. One ASP.NET Core backend host in `src/Api`.
2. One Next.js frontend host, added when its first implementation step is approved.

The backend host composes the shared `src/Framework` project and bounded feature projects. Existing `src/Core/Admin` and `src/Core/Blog` projects remain in place and are approved structural exceptions to the plan's proposed `src/backend/Modules` layout.

Future backend features will follow the same bounded-project and explicit-composition principles. Their exact folder placement must be approved before creation so the current Core convention and the source plan do not diverge silently.

The frontend will use one deployable Next.js application composed from private workspace packages. A frontend feature package is a source and build boundary, not a separately deployed application.

No backend module or frontend package receives its own production process. New executable feature code requires a coordinated build and deployment. Tenant module activation only enables code already included in the deployed release.

## Dependency rules

- `Api` is the backend composition root.
- `Framework` does not reference feature projects.
- Feature projects may reference deliberate Framework contracts.
- Feature projects do not reference `Api`.
- Cross-feature access uses explicit contracts or events rather than another feature's internals.
- Runtime assembly uploads, arbitrary DLL scanning, and tenant-provided executable code are prohibited.
- The frontend host owns routing and deployment configuration; feature packages own their screens and behavior.
- No package may deep-import another package's internal files.

## Consequences

- The application has two production application artifacts: one backend and one frontend.
- Feature boundaries are enforced at build time while deployment remains simple.
- `src/Core/Admin` remains separate from `src/Framework`, overriding the plan's preference to place universal administration inside Framework.
- `src/Core/Blog` remains the first bounded business feature project.
- Existing projects are preserved; DP-0041 performs no project move or rename.
- Architecture tests and explicit composition checks will be introduced by their later approved steps.

## Alternatives rejected

- One production process per feature or module.
- Microservices before operational evidence justifies them.
- A separately deployed frontend per feature.
- Moving or renaming the existing Admin and Blog projects.
- Runtime-loaded tenant modules or executable tenant customization.

## Approval

The product owner approved this ADR on 2026-09-06.
