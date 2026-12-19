# DevOps-Start
Starting the journey to become a DevOps specialist

## 2026-12-14
- **Done:** console app, GitHub Actions build, broke and fixed the pipeline
- **Learned:** a basic GitHub Actions workflow builds my C# program
  automatically on every push, so it works as a safety net,
  but I should always test on my own machine first.
- **Still confused:** the YAML structure (what belongs under what)
- **Next:** tests

## 2026-12-15

### Unit tests
- **Done:** moved the logic to a separate file, added unit tests, and updated build.yml so the pipeline runs them
- **Learned:** the compiler only checks that my code is valid C#. A unit test checks that it does the right thing,
  so a program can compile fine and still calculate wrongly.
    - Logic that calculates something can have a mistake and return a wrong result without any error.
      A unit test checks that the result is right.
    - A condition can work in some cases but not in others. Unit tests check these edge cases automatically,
      so I don't have to run the program by hand many times.
- **Still confused:** what I can put into build.yml and how

### Branches and pull requests
- **Done:** added a branch with a small method that subtracts two numbers, plus the matching unit tests.
  Watched how the action behaves on a pull request and on a merge.
  Changed the workflow so it runs only on pushes to main and on pull requests.
- **Learned:** how to create branches and how pull requests work. I also learned how
  to operate git from within Rider to save desktop space, and that Rider has its limits:
  the real state of the checks can only be seen on GitHub.
  The merge button stays active even when the pipeline is red, because without a rule nothing blocks the merge.
  A pull request run only checks when the PR is opened or gets a new push,
  and after the merge the push run on main checks the result again.
- **Still confused:** how to write the YAML for branch protection (need to read a few docs)

### Branch protection
- **Done:** added a ruleset to the repo to protect the main branch. Now every change needs a passing
  build check from our workflow before it can land on main.
- **Learned:** how to untrack files in git and how to add exceptions to .gitignore.
  I also learned how to add rules to a repo to protect a branch.
- **Still confused:** the meaning of life
- **Next:** Linux runner and Docker

## 2026-12-16
- **Done:** switched to an Ubuntu runner and noticed a big jump in speed (merge run: 1m 20s down to 32s)
- **Learned:** the Ubuntu runner is faster, and Linux is case-sensitive,
  so I have to be careful with file and folder names in build.yml.
- **Still confused:** how toast always falls on its butter side
- **Next:** path filtering

## 2026-12-17 && 2026-12-19
- **Done:** researched workflow syntax to find a filtering method. Added a path filter so the build job doesn't need
  to run on things like a README-only change. The workflow still starts, but the job `build` is skipped.
- **Learned:** what path filtering is and why a normal GitHub `paths-ignore` doesn't work: the whole workflow
  is skipped, so the required check from branch protection stays pending and the PR can't be merged.
  - The `branches` filter of a pull request looks at the branch we merge in, not at the branch I work on.
    `merge_group` is only needed when merge queue is enabled.
  - A job passes a result to the next job with outputs, and the next job reads it with needs.
    A typo like `output` instead of `outputs` will get no value as they have to be the same.
  - A positive filter ("what needs a build?") is safer than a negative one ("is it only docs?"),
  because what if docs got changed but also a feature in the app.
- **Still confused:** women
- **Next:** Linux terminal basics, then Docker images and containers