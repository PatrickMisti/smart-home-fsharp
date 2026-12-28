module Api.Persistence

open System
open Microsoft.Extensions.Configuration

/// Configuration for Akka.Persistence.Sql (section "Persistence" in appsettings.json).
///
/// Provider is a LinqToDB provider name, for example
///   "SQLite.MS"    -> SQLite via Microsoft.Data.Sqlite
///   "PostgreSQL"   -> PostgreSQL via Npgsql
[<CLIMutable>]
type PersistenceOptions =
    { Provider: string
      ConnectionString: string }

let sectionName = "Persistence"

let load (configuration: IConfiguration) : PersistenceOptions =
    match configuration.GetSection(sectionName).Get<PersistenceOptions>() with
    | NonNull options when
        not (String.IsNullOrWhiteSpace options.Provider)
        && not (String.IsNullOrWhiteSpace options.ConnectionString)
        ->
        options
    | _ ->
        failwith $"Konfigurationsabschnitt '%s{sectionName}' (Provider, ConnectionString) fehlt oder ist unvollständig."
