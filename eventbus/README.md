# Wehlney EventBus Packages

This folder contains the EventBus packages in the `unity-packages` repository.

## Packages

- `com.wehlney.eventbus`: in-process EventBus core. No Reflex, no PurrNet, no project-specific dependencies.
- `com.wehlney.eventbus.purrnet`: PurrNet runtime network-event sharing extension. Depends on `com.wehlney.eventbus` and PurrNet.
- `com.wehlney.eventbus.reflex`: Reflex adapter registration helpers. Depends on `com.wehlney.eventbus`, `com.wehlney.eventbus.purrnet`, and Reflex.

## Install from Git

Install packages with `?path=` URLs:

```json
"com.wehlney.eventbus": "https://github.com/Wehlney/unity-packages.git?path=/eventbus/com.wehlney.eventbus#v0.1.0",
"com.wehlney.eventbus.purrnet": "https://github.com/Wehlney/unity-packages.git?path=/eventbus/com.wehlney.eventbus.purrnet#v0.1.0",
"com.wehlney.eventbus.reflex": "https://github.com/Wehlney/unity-packages.git?path=/eventbus/com.wehlney.eventbus.reflex#v0.1.0"
```

Install the core package first, then the PurrNet extension, then the Reflex adapter.

## Versioning

Release tags currently version this repository as a whole. Keep each `package.json` version aligned with the tag unless a package is intentionally versioned on its own.

## Publishing checklist

- Commit all `.meta` files.
- Keep package names stable.
- Update package versions before tagging releases.
- Keep framework-specific DI code in adapter packages only.
- Do not add Rowly Bowly project code to these packages.