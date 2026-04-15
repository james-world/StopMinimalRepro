# `aspire stop` Container Cleanup — Minimal Repro

Demonstrates that `aspire stop` does not clean up containers started by `aspire start`.

## Prerequisites

- [.NET Aspire CLI](https://learn.microsoft.com/dotnet/aspire/) (`aspire` v13.2.2+)
- Docker Desktop running

## Repro Steps

1. Start the AppHost in detached mode:
   ```
   aspire start src/StopMinimalRepro.AppHost/aspire.config.json
   ```

2. Verify the Redis container is running:
   ```
   aspire ps
   docker ps
   ```

3. Stop the AppHost:
   ```
   aspire stop
   ```

4. Check whether the container is still running:
   ```
   docker ps
   ```

## Expected

The Redis container is stopped and removed by `aspire stop`.

## Actual

The Redis container remains running after `aspire stop` and must be cleaned up manually.

## Contrast with `aspire run`

```
aspire run src/StopMinimalRepro.AppHost/aspire.config.json
```

Press CTRL+C — the Redis container is correctly stopped and removed.
