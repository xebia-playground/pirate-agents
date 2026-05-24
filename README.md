# youtube-agents

I am used to create videos about agents.

## Timer App (.NET)

A simple console timer app is available under `src/TimerApp`.

### Build

```bash
cd src/TimerApp
dotnet build
```

### Run

```bash
cd src/TimerApp/TimerApp
dotnet run
```

The app will ask for:
- Timer duration in seconds (must be a whole number between 1 and 86400)
- Optional completion message (defaults to `Time's up!`)

### Test

From the repository root:

```bash
dotnet test src/TimerApp/TimerApp.slnx
```
