# use PowerShell instead of sh:
set windows-shell := ["powershell.exe", "-NoLogo", "-Command"]

default:
	clear
	just --list

install-dotnet-tools:
	clear
	dotnet new tool-manifest --force
	dotnet tool install --local dotnet-outdated-tool
	dotnet tool install --local dotnet-ef

update-dotnet-tools:
	clear
	dotnet tool update --all

check-deprecated:
    dotnet list package --deprecated --include-transitive

check-vulnerable:
    dotnet list package --vulnerable --include-transitive

latest-nuget-packages:
	clear
	dotnet outdated -u

clean-untrack:
	clear
	git clean -fdx

add-migration name:
	clear
	dotnet ef migrations add {{name}} \
		-p src/Services/MainService/DNP.ThisIsAMainService \
		-s src/Services/MainService/DNP.ThisIsAMainService \
		-c AppDbContext \
		-o Infrastructures/EntityFramework/Migrations

remove-migration:
	clear
	dotnet ef migrations remove \
		-p src/Services/MainService/DNP.ThisIsAMainService \
		-s src/Services/MainService/DNP.ThisIsAMainService \
		-c AppDbContext

revert-migration name:
	clear
	dotnet ef database update {{name}} \
		-p src/Services/MainService/DNP.ThisIsAMainService \
		-s src/Services/MainService/DNP.ThisIsAMainService \
		-c AppDbContext

migration-bundle:
	clear
	dotnet ef migrations bundle \
		-p src/Services/MainService/DNP.ThisIsAMainService \
		-s src/Services/MainService/DNP.ThisIsAMainService \
		-c AppDbContext \
		-o deploy/efbundle.exe --force

migration-run:
	clear
	deploy/efbundle.exe --verbose --connection "Data Source=localhost,1433;Initial Catalog=People-Service;User ID=sa;Password=P@ssword;TrustServerCertificate=true;"

build:
	clear
	dotnet clean
	dotnet build NET.slnx

test: build
	clear
	dotnet test src/Services/MainService/DNP.ThisIsAMainService.Tests --no-build --no-restore --verbosity normal

ms-test: build
	clear
	dotnet run \
		--project src/Services/MainService/DNP.ThisIsAMainService.Tests \
		--no-build --no-restore --verbosity normal

start: migration-bundle migration-run
	clear
	dotnet watch \
		--project src/Services/MainService/DNP.ThisIsAMainService \
		--no-build --no-launch-profile --no-restore --verbosity normal 

dotnet-format:
	clear
	dotnet format --exclude **/Migrations