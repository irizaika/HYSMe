
- Install Java
https://www.java.com/en/download/manual.jsp

- cmd
java -version

- Download JMeter Binaries
https://jmeter.apache.org/download_jmeter.cgi

- Start JMeter
Bin/jmeter.bat - GUI

- Tests
  - 01_RegisterUsers.jmx registers and verifies the 100 or 500 accounts in test_users_100.csv, test_users_500.csv.
  - Use a test database. The CSV Data Set in these existing plans currently uses an absolute path; update its filename if you run them from another location.
  - Restore database from backup, script folder: BackupDBsScript.bet and RestoreDBsScript.bat, before running the registration plan again.

  -09_PetAndSightingFunctionalTest.jmx
	- Uses already registered accounts from test_users_100.csv (register them first with the registration plan).
	- Runs one user by default. Each user logs in, lists pets, creates a pet, verifies it appears in their pets, creates a sighting, and verifies both records.
	- The test creates persistent pet and sighting records; use a test database.
	- Run from this directory so the default CSV path resolves:

	  jmeter.bat -n -t 09_PetAndSightingFunctionalTest.jmx

	- To run 10 concurrent users:

	  jmeter.bat -n -t 09_PetAndSightingFunctionalTest.jmx -Jthreads=10

	- Defaults target local HTTPS APIs (Auth API port 7000, Pets API port 7001). For docker-compose.test.yml ports, use:

	  jmeter.bat -n -t 09_PetAndSightingFunctionalTest.jmx -Jprotocol=http -JauthPort=5001 -JpetsPort=5002

	- Override the CSV file with -JusersFile=path-to-csv. Ensure the CSV has a registered account for every thread.

- Additional test plans (all target localhost only). Each plan answers a different question:
  - 02_SmokeTest.jmx — Does the basic system work? One virtual user checks AuthApi health, logs in, and retrieves pets; verifies successful responses.
  - 03_PetsApiFunctionalTest.jmx — Do pet operations behave correctly? An ADMIN user creates, reads, updates, and deletes a test pet; this checks correctness, not performance.
  - 04_LoadTest.jmx — How does the API perform under expected, steady usage? Run one profile at a time (10–100 users) and observe response times and errors.
  - 05_StressTest.jmx — At what increasing user load does the API start degrading? Run one level at a time (25–200 users); watch for rising latency, errors, or instability.
  - 06_SpikeTest.jmx — How does the API handle a sudden traffic surge? 10 users start first, then 90 more join after 30 seconds; observe impact and recovery.
  - 07_EnduranceTest.jmx — Does performance remain stable over time? 20 users run for 30 minutes by default (set 3620 seconds for 60 minutes); monitor resource use and gradual changes.
  - 08_NegativeTest.jmx — Does the API safely reject invalid or unauthorized requests? Checks incorrect login, duplicate/missing registration fields, malformed JSON, unknown pet, and unauthenticated access.
  - 09_PetAndSightingFunctionalTest.jmx — Does the full user journey work? A user logs in, browses pets, creates a pet and sighting, then verifies them; writes persistent records, so use a test database.

- Use dedicated local test databases. In two separate PowerShell windows from the repository root, start the services with isolated SQLite files:

  $env:ConnectionStrings__DefaultConnection='Data Source=jmeter-auth.db'; dotnet run --project .\AuthApi --launch-profile https
  $env:ConnectionStrings__DefaultConnection='Data Source=jmeter-pets.db'; dotnet run --project .\PetsApi --launch-profile https

  AuthApi Development seeds its configured ADMIN account. Register test_users_100.csv in that isolated AuthApi database using the registration plan before running account-based tests. The functional plan defaults to admin@example.com and the local seed password; override them with -JadminEmail and -JadminPassword if needed. The functional plan deletes the record it creates, but stop/failure between POST and DELETE can leave that record behind.

- Run plans from Tests\\JMeter so the default CSV path resolves. The load and stress durations below include the ramp-up plus the requested fully-ramped duration:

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

- For docker-compose.test.yml ports, pass -Jprotocol=http -JauthPort=5001 -JpetsPort=5002. All plans keep the host fixed to localhost. The load/stress/soak CSV is recycled; the 150/200-user stress stages reuse the 100 registered accounts. Monitor the APIs/database during load and stop manually if they become unstable; avoid View Results Tree and use the JTL/Summary Report or HTML report.
