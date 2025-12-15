# atmobeats-backend

A lightweight .NET Web API that powers the **atmobeats** iOS application.

This backend is responsible for handling business logic, external API integrations, and serving data to the mobile client.

## Tech Stack

- .NET Web API
- RESTful architecture
- Azure App Service (hosting)
- OpenAI API
- OpenWeather API

## Features

- Weather-based data processing
- AI-powered music recommendations
- REST endpoints consumed by the iOS app
- Environment-based configuration support

## Configuration

The application uses environment-specific configuration files.

- `appsettings.json` → ignored (contains sensitive data)
- `appsettings.Development.json` → tracked
