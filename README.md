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
- Timer duration in seconds (must be a whole number greater than 0)
- Optional completion message (defaults to `Time's up!`)

### Test

No automated tests are included for this minimal version.
