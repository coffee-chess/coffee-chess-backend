# git

- after each step (adding functionality, tests or classes, removing comments, etc.), if the project builds successfully (including lint checks, excluding tests), create a commit, even if you think the change is small
- use `<gitmoji> #<issue-number> <message>` for commits. Allowed [Gitmoji](https://gitmoji.dev) are ✨ (features), 🐛 (fixes), ♻️ (refactoring and performance), 🧪 (tests), 👷 (CI/CD), 📝 (documentation) and 🔧 (maintenance). The message should start with an action, e.g.
    - `🐛 #123 check the rule before making a move`
    - `✨ #124 add color selection`
    - `♻️ #125 extract search functionality into an interface`
    - `🧪 #126 test draw acceptance`
- every task should have a corresponding issue on GitHub
- an issue title is problem-based, e.g.
    - `The project contains old migrations`
    - `Commit messages are not validated`
    - `All projects target an old version of .NET`
    - `Application projects are scattered across the repository root`
- an issue description contains only two sections, `# Problem` and `# Expected`. Keep each section brief and include just enough context to make it clear, e.g.

```md
# Problem

The repository does not enforce any branch naming conventions.

# Expected

Branch names should follow the template

`<feat|fix|refactor|test|ci|docs|chore>/<issue-number>-<description>`

e.g.

`fix/123-validate-rules-before-move`
`refactor/124-extract-chess-rules-to-interface`
`ci/125-check-linter-rules-on-pull-request`

Branches that do not follow this convention must be rejected.
```

- every issue must be resolved through a pull request. Leave the description empty, as CI automatically adds `Closes #<issue-number>`
- issue branches should be named like `<feat|fix|refactor|test|ci|docs|chore>/<issue-number>-<message>`. The message should start with an action, e.g.
    - `refactor/134-move-projects-to-src`
    - `ci/135-validate-commit-messages`
- there are two long-lived branches, `main` and `develop`. Every pull request goes from an issue branch into `develop`
- `develop` is the default branch on GitHub, so each linked issue closes automatically when the corresponding pull request is merged

# project

- use domain-driven design and name concepts in the language of chess
- model a concept as an entity when its identity matters across changes (e.g. a `Game` remains the same game after a move)
- model a concept as a value object when instances with equal values are interchangeable (e.g. two `TimeControl` values of 5+3)
- make value objects immutable, validate them at creation and compare them by value
- each entity models one business concept (e.g. `Game` or `Player`) and exposes only the state and operations its callers need
- each entity must enforce its own rules and remain valid after every operation, including failed ones
- group entities and value objects into an aggregate when their rules must hold together. Route changes through the aggregate root
- use a domain service when a business rule has no natural home in an entity or value object
- keep business rules in the domain, independent of storage, transport and UI. Application handlers coordinate use cases
- use commands to change domain state and queries to read it
- use domain events to describe facts that other parts of the system need to react to
