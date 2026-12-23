# AI Usage Log

| Date | Issue | Tool | What we asked | What it got wrong | What we changed |
|---|---|---|---|---|---|
| 2026-12-23 | #2 | ChatGPT | Help implement a multi-stage .NET 10 Dockerfile and Docker Compose infrastructure. | The initial runtime image lacked wget required by the existing API health check. | Installed wget in the runtime stage and verified readiness and non-root execution. |
| 2026-12-23 | #2 | ChatGPT | Help diagnose RabbitMQ startup and persistent volume issues. | The initial cause of the cookie permission failure was uncertain. | Repaired local permissions and independently verified fresh-volume startup and data persistence without a permanent workaround. |
| 2026-12-23 | #2 | ChatGPT | Help troubleshoot Ollama image extraction and WSL interruptions. | The exact cause of WSL termination could not be confirmed. | Compacted the WSL virtual disk, retried the image download and verified all three infrastructure services were healthy. |