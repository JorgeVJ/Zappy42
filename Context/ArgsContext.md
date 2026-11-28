# Contexto: parseo y validación de argumentos

> Ámbito: parseo de la línea de comandos y validación de sus valores: `Opt::GetOpt` con
> `Opt::Spec`, `Opt::KeyEntry`, `Opt::Arity` y `Opt::RepeatPolicy`; `Opt::Server::Id` y
> `Opt::Server::Args`; los validadores de `Validators::` y `Validators::Server::`; la cadena
> `ArgValidation::ArgValidatorChain` con sus `IArgValidator`; el tipo `Result`, y los textos de
> `Messages::` y `Errors::`.
> No cubre qué hace el servidor una vez validado (ver [`NetworkContext.md`](NetworkContext.md)) ni
> la tabla de opciones del cliente, que se declara en `Client/main.cpp` (ver
> [`ClientAIContext.md`](ClientAIContext.md)).
> **Archivos que cubre**: `Core/GetOpt.*`, `Core/validators.*`, `Core/Result.h`, `Core/errors.h`,
> `Server/ArgValidation.*`, `Server/servervalidators.*`, `Server/serveroptions.h`, `Tests/**`
> Verificado contra el código el <YYYY-MM-DD>. Si el código y este documento discrepan, manda el
> código — actualízalo en el mismo cambio que toque cualquiera de los ficheros de arriba.
> [`ARCHITECTURE.md`](../ARCHITECTURE.md) §5 solo resume.

## 1. `Opt::GetOpt` — qué es

<Modelo mental en una frase y firma pública de `Opt::GetOpt`, `Opt::Spec` y `Opt::KeyEntry`.>

## 2. Las tres fases de validación del servidor

`Server/main.cpp` encadena tres pasos y sale con código 1 en cuanto uno falla:

1. `opts.parse(argc, argv, &errors)`: parseo sintáctico con `Opt::Server::specs` y `Opt::Server::key_table`.
2. `validate_arity(opts.values, opts.specs, &errors)`: aridad de cada opción.
3. `ArgValidation::ValidateServerArgs(opts, args, &errors)`: valores semánticos, que rellenan
   `Opt::Server::Args` y devuelven un `Result` (`.Ok`, `.Message`).

<Invariantes de cada fase.>

## 3. Cómo añadir una opción nueva

1. <paso: `Server/serveroptions.h`, el `Id`, el `Spec` y la entrada en `key_table`>
2. <paso: validador en `Server/servervalidators.*` y/o `Server/ArgValidation.*`>
3. <paso: caso de test en `Tests/GetOpt/` o `Tests/Validators/`>

## 4. Trampas confirmadas específicas de este flujo

- <trampa>

## 5. Cómo verificarlo

Solo en Linux (el `Makefile` aborta en cualquier otro sistema; en Windows se usa Docker o WSL):

- `make test_get_opt`: compila `Tests/GetOpt/server` y `Tests/GetOpt/client` y ejecuta `Tests/GetOpt/test.sh`.
- `make test_validators`: compila `Tests/Validators/server` y ejecuta `Tests/Validators/test.sh`.
  `Tests/Validators/client.cpp` no se compila en ningún target (ver `DEVX-02` en
  [`ROADMAP.md`](../ROADMAP.md)).
