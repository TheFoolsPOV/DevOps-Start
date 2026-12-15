# DevOps-Start
Starting the journey to become a DevOps specialist

# Session 1
- **Done:** console app, GitHub Actions build, broke and fixed the pipeline
- **Learned:** a basic GitHub Actions workflow builds my C# program
  automatically on every push, so it works as a safety net,
  but I should always test on my own machine first.
- **Still confused:** the YAML structure (what belongs under what)
- **Next:** tests

# Session 2
- **Done:** moved the logic to a separate file, added unit tests, and updated build.yml so the pipeline runs them
- **Learned:** the compiler only checks that my code is valid C#. A unit test checks that it does the right thing,
  so a program can compile fine and still calculate wrongly.
    - Examples:
        - Logic that calculates something can have a mistake and return a wrong result without any error.
          A unit test checks that the result is right.
        - A condition can work in some cases but not in others. Unit tests check these edge cases automatically,
          so I don't have to run the program by hand many times.
- **Still confused:** what I can put into build.yml and how
- **Next:** branches and pull requests

# Session 3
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
- **Next:** branch protection, Linux runner and Docker

# Session 4
- **Done:** added a ruleset to the repo to protect main branch now everything should require a build check from 
  our workflow as long as it lands on the main branch
- **Learned:** how to untrack files on git and how to add exceptions to gitignore i also learned how to 
  add rules to a repo to protect a branch.
- **Still Confused:** the meaning of life
- **Next:** Linux runner and Docker