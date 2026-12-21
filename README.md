# Build Circle Superheroes tech test - Samu Lang

## Summary

This repository takes the small battle API from Build Circle's live coding exercise and turns it, in 18 small stacked PRs ([#42](https://github.com/langsamu/superheroes-dotnet/pull/42) to [#59](https://github.com/langsamu/superheroes-dotnet/pull/59)), into a tested and observable service that a team can run. Every pull request is built, tested and deployed to its own live Azure preview, so each change can be seen running.

The work consists of these parts:
1. CI testing and deployment;
1. specific exercise tasks (shared state, weakness, validation, failures and `/heroes`);
1. better code (modern C#, declarative request pipeline and problem details); and
1. assorted features (ties, caching, MCP, OpenAPI, metrics, OpenTelemetry, logging, health anb conterization).

## Demos: See every change running

> [!NOTE]
> The preview links below were changed to Wayback Machine snapshots when the Azure preview environments were decommissioned.

Every pull request is automatically deployed to its own live preview. The web app is deleted when the PR closes.

**Start here:** the [Swagger UI](https://web.archive.org/web/20261221121723/https://superheroes-pr-59.azurewebsites.net/swagger/index.html) of the complete app documents every response and lets you call the API from the browser.

Some previews that show a change well:

- **[#45](https://github.com/langsamu/superheroes-dotnet/pull/45)**: in Batman vs Joker, Joker now wins, because Batman's weakness takes a point.
  - [superheroes-pr-45.azurewebsites.net/battle?hero=Batman&villain=Joker](https://web.archive.org/web/20261221122545/https://superheroes-pr-45.azurewebsites.net/battle?hero=Batman&villain=Joker)
- **[#46](https://github.com/langsamu/superheroes-dotnet/pull/46)**: Joker as the hero returns `400`, and an unknown hero returns `404`.
  - [superheroes-pr-46.azurewebsites.net/battle?hero=Joker&villain=Batman](https://web.archive.org/web/20261221122706/https://superheroes-pr-46.azurewebsites.net/battle?hero=Joker&villain=Batman)
  - [superheroes-pr-46.azurewebsites.net/battle?hero=Nobody&villain=Joker](https://web.archive.org/web/20261221122834/https://superheroes-pr-46.azurewebsites.net/battle?hero=Nobody&villain=Joker)
- **[#50](https://github.com/langsamu/superheroes-dotnet/pull/50)**: a missing hero returns a problem details body.
  - [superheroes-pr-50.azurewebsites.net/battle?villain=Joker](https://web.archive.org/web/20261221123001/https://superheroes-pr-50.azurewebsites.net/battle?villain=Joker)
- **[#58](https://github.com/langsamu/superheroes-dotnet/pull/58)**: the readiness and liveness endpoints.
  - [superheroes-pr-58.azurewebsites.net/health/ready](https://web.archive.org/web/20261221123102/https://superheroes-pr-58.azurewebsites.net/health/ready)
  - [superheroes-pr-58.azurewebsites.net/health/live](https://web.archive.org/web/20261221122737/https://superheroes-pr-58.azurewebsites.net/health/live)

## Details: What is delivered

- **Phase 1: Fundamentals first**: The path to production comes before any code change, so that every later change is tested and can be tried in a browser.
  - Continuous integration
    - [#42](https://github.com/langsamu/superheroes-dotnet/pull/42): GitHub Actions runs `dotnet test` on every push and pull request.
  - Preview deployments as code
    - [#43](https://github.com/langsamu/superheroes-dotnet/pull/43): Each PR deploys to its own Azure App Service web app from a Bicep template, with OIDC login through a managed identity and no stored credentials, and the app is deleted on close. PRs from other forks are skipped, as they would run untrusted code with Contributor rights.
- **Phase 2: The exercise**: This is the scope of the one-hour interview. Each change is the smallest one that solves the problem, and each starts with a failing test that is pushed alone, before the fix.
  - Shared state
    - [#44](https://github.com/langsamu/superheroes-dotnet/pull/44): Each battle uses only its own characters, where `static` fields used to leak a character from the previous battle into the next.
  - Weakness rule
    - [#45](https://github.com/langsamu/superheroes-dotnet/pull/45): Batman vs Joker now gives Joker (7.3 < 8.2), because the penalty is applied to a local score and does not build up on shared data.
  - Validation
    - [#46](https://github.com/langsamu/superheroes-dotnet/pull/46): A missing parameter or wrong type returns `400`, an unknown name returns `404`, and only a hero can fight a villain.
  - Upstream failures
    - [#47](https://github.com/langsamu/superheroes-dotnet/pull/47): An error or invalid data from upstream returns `502` and a timeout returns `504`, where an S3 error page used to reach the JSON parser.
  - Heroes endpoint
    - [#48](https://github.com/langsamu/superheroes-dotnet/pull/48): `GET /heroes` lists the heroes, and both README acceptance cases are tests.
- **Phase 3: Better code**
  - Modern, readable code
    - [#49](https://github.com/langsamu/superheroes-dotnet/pull/49): Current C# and SDK idioms, nullable reference types, central package management, `.slnx`, xUnit v3 and Dependabot, in 27 mechanical commits that are each green, so that later diffs show logic rather than style.
  - Request pipeline
    - [#50](https://github.com/langsamu/superheroes-dotnet/pull/50): The 60-line battle action becomes model binding, validation attributes and filters, with an empty action body, [RFC 9457](https://www.rfc-editor.org/rfc/rfc9457) problem details for every error (an unknown name is now one more `400`), immutable records, and a description that explains the cost of indirection.
- **Phase 4: Features**
  - Tie handling
    - [#51](https://github.com/langsamu/superheroes-dotnet/pull/51): A tie returns `501 Not Implemented` with problem details on purpose, instead of a guessed winner, and a later rule is a one-filter change.
  - Caching
    - [#52](https://github.com/langsamu/superheroes-dotnet/pull/52): The character data is fetched once with `HybridCache` and kept for five minutes, and failures are not cached.
  - AI agent access
    - [#53](https://github.com/langsamu/superheroes-dotnet/pull/53): An MCP server with `battle` and `list_heroes` tools that call the app's own HTTP API, so every rule exists in one place only.
  - API documentation
    - [#54](https://github.com/langsamu/superheroes-dotnet/pull/54): An OpenAPI document generated from the code, with every response documented, and Swagger UI.
  - Observability
    - [#55](https://github.com/langsamu/superheroes-dotnet/pull/55): A battle counter whose tag values are bounded, so random names cannot create new time series.
    - [#56](https://github.com/langsamu/superheroes-dotnet/pull/56): OpenTelemetry traces, metrics and logs over OTLP, with one trace for each MCP tool call, down to the S3 download, shown in the description with screenshots.
    - [#57](https://github.com/langsamu/superheroes-dotnet/pull/57): Source-generated structured logs for each decision of a battle, quiet at the default level.
  - Health checks
    - [#58](https://github.com/langsamu/superheroes-dotnet/pull/58): Liveness checks nothing and readiness checks that the data loads, so an S3 outage takes the app out of the load balancer instead of restarting it.
  - Containers
    - [#59](https://github.com/langsamu/superheroes-dotnet/pull/59): A multi-stage build on a chiseled image, and Docker Compose with an Aspire dashboard that shows all the telemetry.

## How the work was done

- [#1](https://github.com/langsamu/superheroes-dotnet/pull/1) is a verbatim chronological record of the work as it was done - instructing an LLM, reviewing each change and directing it before committing. It is not intended for review.
- [#42 to #59](https://github.com/langsamu/superheroes-dotnet/stack/60) break down the work into managable, readable, explained and annotated changesets optimized for review. 

## Data model limits

The heroes data model is unchanged from the original, but it would deserve its own treatment. Though I'm not a comics aficionado, here are some shortcomings compared to lore: 

- A character is either a hero or a villain. Antiheroes such as Catwoman fit neither, and characters change sides.
- A battle has exactly two characters. Teams fight villains, villains team up, and heroes fight heroes.
- One score decides the outcome. In comics, preparation, tactics and equipment often decide a fight.
- A weakness is the name of one villain, and only heroes have one. In the comics, Superman's weakness is kryptonite, which is not a character.
- Hero and villain must be different characters, so Two-Face cannot fight himself.
- Temporally static. Comics dynamics change over the story arc.

<details>
<summary>Original exercise README</summary>

# Build Circle Superheroes tech test

Superheroes and supervillains are always battling it out, but how do we know who wins? This repo contains an API that gives us that answer. The API contains a `/battle` endpoint which takes a hero and a villain and returns the character that wins. 

The characters and their stats are stored in a json file stored in AWS S3 - https://s3.eu-west-2.amazonaws.com/build-circle/characters.json

Our `BattleController` pulls the json file from S3 and works out the winner by comparing the scores from the json.


## Battle endpoint

Have a look at the `/battle` endpoint. How would you make this better?

How would you improve the tests in `./Superheroes.Tests/BattleTests.cs`?

## Weaknesses

Some superheroes are particularly weak against certain supervillains. If a hero has a villain specifed in their `weakness` field then they have 1 point knocked off their score when fighting that villain. This can affect the outcome of the battle.

Change the `/battle` endpoint to support this functionality.

## Validation

Superheroes can obviously only fight supervillains and vice versa. Add some validation to make sure that this requirement is met and that the opposite is not possible.


## Acceptance tests

Run the application with `dotnet run --project Superheroes` (it listens on http://localhost:8080).

1. Should return Joker - http://localhost:8080/battle?hero=Batman&villain=Joker
2. Should return Superman - http://localhost:8080/battle?hero=Superman&villain=Lex%20Luthor

</details>
