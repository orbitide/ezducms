# EzduCms Framework

This project is the shared backend framework consumed by the Api host and bounded feature projects.

Framework capabilities are added as feature-oriented folders inside this project when their implementation step begins. Planned areas include `Abstractions`, `Tenancy`, `Identity`, `Authorization/Roles`, `Authorization/Acl`, `Authorization/AccessManagement`, `Persistence`, and `Operations`.

Implementation types are internal by default. Only intentional host and feature extension contracts are public. The Framework project must not reference Api, Admin, Blog, or another feature project.

`Core/Admin` remains a separate existing project by product-owner decision. It is not moved into Framework.
