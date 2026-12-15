# Exercise 5
The `.cs.txt` file is intentionally excluded from compilation. Copy it to `Controllers/AmbiguousRoutesController.cs`, run the app, capture the exact ambiguity exception from your machine, then delete the copied file.
Fix A: use distinguishable constraints such as `{id:int}` and `{name:alpha}`.
Fix B: use a distinct literal route such as `by-name/{name:alpha}`. The active controller demonstrates Fix B.
