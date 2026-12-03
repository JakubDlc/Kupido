# Zu Kupido beitragen

AGENTS.md beschreibt den verbindlichen Projektworkflow. Jeder Beitrag beginnt mit einem Issue mit stabilen REQ-IDs. Branch und OpenSpec-Change verwenden die Issue-Nummer. Der Pull Request enthält `Closes #<Issue>`, den Change und ausgeführte Tests.

```mermaid
flowchart LR
    I[GitHub Issue] --> S[OpenSpec Proposal und Delta-Spec]
    S --> B[Feature-Branch]
    B --> T[Szenariotests ergänzen]
    T --> U[Implementierung]
    U --> V[Lokale Prüfung]
    V --> P[Pull Request]
    P --> R[Unabhängiges Review]
    P --> C[CI]
    R --> M
    C --> M[Merge durch Teammitglied]
    M --> A[OpenSpec archivieren]
```

Auf `main` sind direkte Pushes, Force-Pushes und Löschung untersagt. Jeder Merge benötigt einen Pull Request, ein unabhängiges menschliches Review, geklärte Review-Konversationen und die erfolgreichen Pflichtchecks aus der [CI-Dokumentation](docs/ci.md). Menschliche Reviewer übernehmen die Prüfung und den Merge. Die KI-Transparenz steht in Commit-Trailern und in der PR-Vorlage.
