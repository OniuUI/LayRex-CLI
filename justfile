# LayReX CLI — just recipes (https://github.com/casey/just)
# Run from this directory: `just build`, `just pack`, etc.

cli := "src/LayReX.CLI/LayReX.CLI.csproj"
layered_chat := "../LayeredChat"

default:
	@just --list

build:
	dotnet build "{{cli}}" -c Release

pack out="artifacts":
	dotnet pack "{{cli}}" -c Release -o "{{out}}"

validate-example:
	dotnet run --project "{{cli}}" -- layer validate "{{layered_chat}}/deploy/version-pod/example-bundle"

run-cli *ARGS:
	dotnet run --project "{{cli}}" -- {{ARGS}}

control-plane:
	dotnet run --project "{{layered_chat}}/src/ControlPlane/LayeredChat.ControlPlane/LayeredChat.ControlPlane.csproj" --urls http://localhost:5050/

clean:
	dotnet clean "{{cli}}"
