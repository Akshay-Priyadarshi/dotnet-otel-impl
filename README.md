# Open Telemetry Test Application

This is a sample .NET application that demonstrates the integration of
OpenTelemetry for tracing and monitoring. The application is configured to send
telemetry data to Honeycomb.io for analysis.

## Prerequisites

- .NET 6.0 SDK or later
- An account on Honeycomb.io
- Set up your Honeycomb API key and dataset

## Configuration

The application uses environment variables to configure OpenTelemetry. You can
set these variables in your development environment or in the `secrets.json`
file for local development.

- `OTEL_SERVICE_NAME`: The name of the service (e.g., "OtelTest.Api")
- `OTEL_SERVICE_VERSION`: The version of the service (e.g., "1. 0.0")
- `OTEL_EXPORTER_OTLP_PROTOCOL`: The protocol to use for exporting telemetry
  data (e.g., "http/protobuf")
- `OTEL_EXPORTER_OTLP_ENDPOINT`: The endpoint for the Honeycomb.io API (e.g.,
  "https://api.honeycomb.io")
- `OTEL_EXPORTER_OTLP_HEADERS`: Headers for authentication (e.g.,
  "x-honeycomb-team=YOUR_API_KEY")

## Running the Application

1. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/otel-test.git
   cd otel-test
   ```

2. Set the required environment variables or update the `secrets.json` file with
   your Honeycomb.io credentials.

3. Build and run the application:
   ```bash
   dotnet build
   dotnet run --project OtelTest.Api
   ```
4. Access the API endpoint to generate telemetry data:
   ```bash
   curl http://localhost:5000/weather/forecast
   ```

## Viewing Telemetry Data

Log in to your Honeycomb.io account and navigate to the dataset you specified in
the configuration. You should see traces and metrics from the OtelTest.Api
application.

## Contributing

Contributions are welcome! Please open an issue or submit a pull request for any
improvements or bug fixes.

## License

This project is licensed under the MIT License. See the LICENSE file for
details.

## Acknowledgments

- Thanks to the OpenTelemetry community for their excellent tools and
  documentation.
- Thanks to Honeycomb.io for providing a great platform for observability.
