# AI Notes

## How I worked

I used an AI-assisted development workflow. Claude helped me draft code, create tests, and troubleshoot issues in smaller increments. I reviewed the suggestions, integrated the changes, built and ran the application, and checked the results against the requirements before moving forward.

I took responsibility for validating the implementation, correcting issues, and deciding what changes were actually needed.

## 1. Tools used

- **Claude:** Planning, code suggestions, test creation, debugging, code review, and documentation.
- **Visual Studio 2026:** Code implementation, building, running, debugging, testing, and Git.

## 2. Prompts that helped most

Some of the prompts I used during development:

1. "Turn this exercise into a .NET build plan. For each increment, provide the implementation, a way to verify it, and a suggested commit message."

   This helped me organize the work into manageable steps and verify each part.

2. "These build errors appeared after I added the Open-Meteo tests."

   I shared screenshots of the Visual Studio Error List. By checking the Project column, I identified that the test file was in Weather.Web instead of Weather.Tests. The code itself was fine, so I corrected the project placement rather than changing working code.

3. "Review the finished application like a senior engineer and identify potential issues or improvements."

   This helped me identify a data-validation issue in the storage implementation, which I investigated and corrected.

## 3. Where the AI was wrong

**Invalid saved files were accepted.**

The initial storage implementation handled malformed JSON, but it also accepted a file containing `{}` and returned it as valid weather data with default temperatures of 0.

- **Detected:** I requested a review of the working application and then ran a test to reproduce the issue.
- **Corrected:** I updated the storage validation to check whether the date inside the saved file matches the requested date. If it doesn't match, the application fetches the weather again instead of returning invalid data.

**A filter label was unclear.**

The AI initially named the temperature filter "Low of at least." When I tested the page, I found the wording confusing from a user's perspective, so I changed it to make the purpose clearer.

## 4. What I did myself, and why

I used AI to accelerate development, but I focused on reviewing the implementation, testing real scenarios, and making decisions based on the requirements.

- **Real API verification:** I checked the actual Open-Meteo API response and tested the application with the exercise's four dates, including April 31. Unit tests use a fake API, so I also wanted to verify the real integration.
- **Usability:** I tested the page from a user's perspective and identified the unclear temperature filter label.
- **Scope control:** I removed a date-range filter that the AI had introduced. Since the exercise only involved three dates, I felt the additional filter was unnecessary and that a simpler interface was more appropriate.
- **Debugging:** I investigated build errors and identified the incorrect test project placement instead of making unnecessary code changes.
- **Data validation:** I reviewed the storage behavior, identified the invalid saved-data scenario, and improved the validation.
- **Commit organization:** I chose increments that covered complete functional pieces rather than committing every tiny change. This made the Git history easier to follow and review.

## 5. Overall approach

I treated AI as a development assistant, not as a replacement for engineering judgment. I used it to speed up implementation, but I reviewed the generated code, verified the behavior, tested edge cases, removed unnecessary functionality, and made the final implementation decisions.

My focus was to deliver a working, maintainable solution that met the exercise requirements without adding unnecessary complexity.