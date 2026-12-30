# Implementation Notes

## Added Project Infrastructure

- Added `GovernmentalDocumentsSystem.csproj` for a .NET 8 console application.
- Added this implementation notes file for choices not stated in the README.

## Persistence

- JSON files are stored in the existing `Data/` or `data/` directory found from the working directory or application base directory.
- Data is initialized only when a JSON file does not exist.
- JSON property names use camelCase.

## Input and Validation

- Invalid menu, document, application, and request selections produce a message and allow the user to continue.
- The administrator uses fixed credentials `ad` / `0`.

## Ownership and Security

- Citizen application and pending-request queries are restricted to the logged-in citizen.
- Balance updates and issued-request status changes occur only after a sufficient balance check.
