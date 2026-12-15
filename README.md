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