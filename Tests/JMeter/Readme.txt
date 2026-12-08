
- Install Java
https://www.java.com/en/download/manual.jsp

- cmd
java -version

- Download JMeter Binaries
https://jmeter.apache.org/download_jmeter.cgi

- Start JMeter
Bin/jmeter.bat - GUI

-Tests
  - Register100Users.jmx (Register500Users.jmx some would fail)
	- Registers 100 users from test_users_100.csv. The CSV file must be in the same directory as the JMX file.
	- Login and registration endpoints must be running (Auth API port 7000). Use a test database.
	- Logs in users after registration to verify the accounts were created.

  -PetAndSightingUserJourney.jmx
	- Uses already registered accounts from test_users_100.csv (register them first with the registration plan).
	- Runs one user by default. Each user logs in, lists pets, creates a pet, verifies it appears in their pets, creates a sighting, and verifies both records.
	- The test creates persistent pet and sighting records; use a test database.
	- Run from this directory so the default CSV path resolves:

	  jmeter.bat -n -t PetAndSightingUserJourney.jmx

	- To run 10 concurrent users:

	  jmeter.bat -n -t PetAndSightingUserJourney.jmx -Jthreads=10

	- Defaults target local HTTPS APIs (Auth API port 7000, Pets API port 7001). For docker-compose.test.yml ports, use:

	  jmeter.bat -n -t PetAndSightingUserJourney.jmx -Jprotocol=http -JauthPort=5001 -JpetsPort=5002

	- Override the CSV file with -JusersFile=path-to-csv. Ensure the CSV has a registered account for every thread.
