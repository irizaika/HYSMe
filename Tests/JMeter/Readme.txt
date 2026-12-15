
- Install Java
https://www.java.com/en/download/manual.jsp

- cmd
java -version

- Download JMeter Binaries
https://jmeter.apache.org/download_jmeter.cgi

- Start JMeter
Bin/jmeter.bat - GUI

Test plan overview
  - 01_RegisterUsers.jmx registers accounts from test_users_500.csv (500 accounts by default). The 100-account CSV is a subset of those accounts. Register accounts once per test database; re-registering existing emails will fail.
  - 02_SmokeTest.jmx checks AuthApi health, login, and pet retrieval with one user.
  - 03_PetsApiFunctionalTest.jmx verifies ADMIN pet CRUD operations.
  - 04_LoadTest.jmx measures expected usage at 10, 25, 50, or 100 users.
  - 05_StressTest.jmx increases load from 25 through 200 users to observe degradation.
  - 06_SpikeTest.jmx starts 10 users, then adds 90 after 30 seconds.
  - 07_EnduranceTest.jmx checks stability with 20 users for 30 minutes by default; 60 minutes is also supported.
  - 08_NegativeTest.jmx checks invalid login/registration, malformed JSON, unknown pets, and unauthenticated access.
  - 09_PetAndSightingFunctionalTest.jmx logs in, browses pets, creates a pet and sighting, and verifies them. It writes data; use a test database.

Use a dedicated test database. Some JMX files use a CSV path that may need updating if you move the files. Account-based tests require accounts registered in the same AuthApi database; the pet/sighting journey also writes records.

Option A — Run individual plans with JMeter
  Use this option when you want to run individual .bat launchers or open a plan in the JMeter GUI. Start the APIs yourself and use a dedicated test database.

  For local APIs, open two PowerShell windows from the repository root:
    $env:ConnectionStrings__DefaultConnection='Data Source=jmeter-auth.db'; dotnet run --project .\AuthApi --launch-profile https
    $env:ConnectionStrings__DefaultConnection='Data Source=jmeter-pets.db'; dotnet run --project .\PetsApi --launch-profile https

  AuthApi Development seeds an ADMIN account. Register test_users_500.csv once against this AuthApi database before account-based plans. The CSV includes the 100 accounts used by load/stress/endurance plans. The Pets API CRUD plan uses admin@example.com and the local seed password by default; override with -JadminEmail and -JadminPassword if needed.

  Run from Explorer or Command Prompt using the launchers in Tests\\JMeter. Set JMETER_HOME if JMeter is not installed at C:\\apache-jmeter-5.6.3. The launchers save a JTL and HTML report under Tests\\JMeter\\Results with unique names:
    run_01_RegisterUsers.bat
    run_02_SmokeTest.bat
    run_03_PetsApiFunctionalTest.bat
    run_04_LoadTest.bat       (choose 10, 25, 50, or 100 users)
    run_05_StressTest.bat     (choose 25, 50, 100, 150, or 200 users)
    run_06_SpikeTest.bat
    run_07_EnduranceTest.bat  (choose 30 or 60 minutes)
    run_08_NegativeTest.bat
    run_09_PetAndSightingFunctionalTest.bat

  Extra JMeter properties can be passed to the launchers, for example:
    run_09_PetAndSightingFunctionalTest.bat -Jthreads=10
    run_09_PetAndSightingFunctionalTest.bat -JusersFile=test_users_500.csv -Jthreads=50

  Load profiles: 10 users/10s ramp/130s total, 25/25/325s, 50/50/350s, and 100/100/400s. Stress profiles run for 130s with a 10s ramp. Endurance uses 20 users for 1820s or 3620s (30 or 60 minutes at full load, plus ramp-up). Load/stress/endurance CSV data is recycled; higher stress levels reuse accounts. Registration and the pet/sighting journey write data. Monitor the APIs/database and stop manually if they become unstable. Avoid View Results Tree; use the JTL or HTML report.

For a custom direct CLI run, change to Tests\\JMeter so CSV paths resolve, then invoke JMeter with the selected plan and properties. Examples:
  jmeter.bat -n -t 02_SmokeTest.jmx -l smoke.jtl
  jmeter.bat -n -t 04_LoadTest.jmx -l load-10.jtl -Jthreads=10 -JrampUp=10 -JdurationSeconds=130
  jmeter.bat -n -t 04_LoadTest.jmx -l load-25.jtl -Jthreads=25 -JrampUp=25 -JdurationSeconds=325
  jmeter.bat -n -t 04_LoadTest.jmx -l load-50.jtl -Jthreads=50 -JrampUp=50 -JdurationSeconds=350
  jmeter.bat -n -t 04_LoadTest.jmx -l load-100.jtl -Jthreads=100 -JrampUp=100 -JdurationSeconds=400

  jmeter.bat -n -t 05_StressTest.jmx -l stress-25.jtl -Jthreads=25 -JrampUp=10 -JdurationSeconds=130
  jmeter.bat -n -t 05_StressTest.jmx -l stress-50.jtl -Jthreads=50 -JrampUp=10 -JdurationSeconds=130
  jmeter.bat -n -t 05_StressTest.jmx -l stress-100.jtl -Jthreads=100 -JrampUp=10 -JdurationSeconds=130
  jmeter.bat -n -t 05_StressTest.jmx -l stress-150.jtl -Jthreads=150 -JrampUp=10 -JdurationSeconds=130
  jmeter.bat -n -t 05_StressTest.jmx -l stress-200.jtl -Jthreads=200 -JrampUp=10 -JdurationSeconds=130

  jmeter.bat -n -t 06_SpikeTest.jmx -l spike.jtl
  jmeter.bat -n -t 07_EnduranceTest.jmx -l endurance.jtl -JdurationSeconds=1820
  jmeter.bat -n -t 07_EnduranceTest.jmx -l endurance-60m.jtl -JdurationSeconds=3620
  jmeter.bat -n -t 08_NegativeTest.jmx -l negative.jtl


  Option B — Run tests in Docker (recommended)
	Open PowerShell in the repository root, where docker-compose.test.yml is located. If scripts are blocked in this session, run:
	  Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass

	Run one test with run-performance-docker.ps1. It builds/starts the API containers and saves results under Results\Docker\<Test>-<start timestamp>:
		- Smoke test: .\run-performance-docker.ps1 -Test Smoke

		- Register the 500 test accounts:	.\run-performance-docker.ps1 -Test Register

		- Load test – 10 users:		.\run-performance-docker.ps1 -Test Load -Threads 10 -RampUp 10 -DurationSeconds 130
		- Load test – 50 users:		.\run-performance-docker.ps1 -Test Load -Threads 50 -RampUp 50 -DurationSeconds 350
		- Load test – 100 users:	.\run-performance-docker.ps1 -Test Load -Threads 100 -RampUp 100 -DurationSeconds 400

		- Stress test – 100 users:	.\run-performance-docker.ps1 -Test Stress -Threads 100 -RampUp 10 -DurationSeconds 130

		- Spike test:				.\run-performance-docker.ps1 -Test Spike
		
		- Endurance test – 30 minutes:		.\run-performance-docker.ps1 -Test Endurance -DurationSeconds 1820
		- Full pet and sighting journey – 10 users:		.\run-performance-docker.ps1 -Test PetJourney -Threads 10

	To run the full sequence sequentially, use:
	  .\run-performance-suite-docker.ps1
	Register accounts first if they are not already present in db\auth.db; the suite does not register them. It snapshots both databases, then runs Smoke, PetsFunctional, all four load profiles, all five stress profiles, Spike, 30-minute Endurance, Negative, and PetJourney (10 users). It saves a JTL and HTML report in a separate Results\Docker folder named with each test and its start date/time (24-hour clock). After the last test or a test failure, it stops Compose and restores both snapshots. Timestamped database backups are retained in db. Monitor resources during stress testing; press Ctrl+C to stop and allow cleanup to finish. If PowerShell is forcibly closed, stop Docker and manually restore using the snapshot filenames printed by the suite.

	A single test leaves Docker running by default. Add -StopAfter to stop it when the test ends, or run .\stop-performance-docker.ps1 later. Compose shutdown removes the containers and network but preserves db\auth.db and db\pet.db.