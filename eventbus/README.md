# Wehlney EventBus Packages

This folder is a Unity Package Manager monorepo for the Wehlney EventBus stack.

## Packages

- `com.wehlney.eventbus`: pure in-process EventBus core. No Reflex, no PurrNet, no project-specific dependencies.
- `com.wehlney.eventbus.purrnet`: PurrNet runtime network-event sharing extension. Depends on `com.wehlney.eventbus` and PurrNet.
- `com.wehlney.eventbus.reflex`: Reflex adapter registration helpers. Depends on `com.wehlney.eventbus`, `com.wehlney.eventbus.purrnet`, and Reflex.

## Install From Git

After this folder is pushed to GitHub, install packages with `?path=` URLs:

```json
"com.wehlney.eventbus": "https://github.com/wehlney/wehlney-unity-packages.git?path=/eventbus/com.wehlney.eventbus#v0.1.0",
"com.wehlney.eventbus.purrnet": "https://github.com/wehlney/wehlney-unity-packages.git?path=/eventbus/com.wehlney.eventbus.purrnet#v0.1.0",
"com.wehlney.eventbus.reflex": "https://github.com/wehlney/wehlney-unity-packages.git?path=/eventbus/com.wehlney.eventbus.reflex#v0.1.0"
```

Install the core package first, then the PurrNet extension, then the Reflex adapter.

## Versioning

Keep each `package.json` version aligned with the Git tag unless intentionally versioning packages independently.

Recommended first tag:

```powershell
git tag v0.1.0
git push origin v0.1.0
```

## Publishing Checklist

- Commit all `.meta` files.
- Keep package names stable.
- Update package versions before tagging releases.
- Keep framework-specific DI code in adapter packages only.
- Do not add Rowly Bowly project code to these packages.