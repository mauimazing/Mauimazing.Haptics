2. Change three repo settings (in the repo's Settings on GitHub):
- Rules → Rulesets: protect main by requiring a pull request and a passing CI check.

3. Set up NuGet publishing (one-time). release.yml uses NuGet Trusted Publishing, so you don't need an API key:
- On nuget.org, go to your account → Trusted Publishing and add a policy: owner mauimazing, repository Mauimazing.Haptics, workflow release.yml, environment nuget.
- On GitHub, create an environment named nuget (Settings → Environments).
- Add a repository secret named NUGET_USER containing your nuget.org username.

4. Add a package icon. Put a 128×128 PNG at assets/icon.png. The build adds it to the package automatically. Do this before the first release, because each published version keeps the icon it shipped with.

5. Build the first feature: system haptics. This is the first roadmap item: selection, success, warning, error and impacts. Do it on a branch, with a PR titled feat: add system haptics. Merging it makes release-please open the 0.1.0 release PR, and merging that PR publishes to NuGet. The sample app gets buttons for each haptic, so you can feel them on a phone.