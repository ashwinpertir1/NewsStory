# AI Usage Log

| Date | Issue | Tool | What we asked | What it got wrong | What we changed |
|---|---|---|---|---|---|
| 2026-12-24 | #3 | ChatGPT | Help configure Angular ESLint and integrate lint checks into GitHub Actions. | The initial baseline instructions expected a clean working tree, but Angular CLI added a local analytics identifier. | Removed the unrelated analytics change, configured TypeScript and HTML linting, and verified a clean dependency installation, linting, tests and production build. |
| 2026-12-24 | #3 | ChatGPT | Help implement automated backend test reporting using TRX results and GitHub Actions job summaries. | No functional error was observed during local testing. GitHub-hosted execution remained unverified at implementation time. | Added a PowerShell script to aggregate TRX counters, verified it against two test result files, and simulated Markdown summary generation using GITHUB_STEP_SUMMARY. |