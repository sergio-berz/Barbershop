import { PostgreSqlContainer } from '@testcontainers/postgresql'
import { randomBytes } from 'node:crypto'
import { spawn } from 'node:child_process'
import { fileURLToPath } from 'node:url'

const backend = fileURLToPath(new URL('../backend/', import.meta.url))
const e2e = fileURLToPath(new URL('./', import.meta.url))
const playwright = fileURLToPath(import.meta.resolve('@playwright/test/cli'))

function run(command, args, cwd, env) {
  return new Promise((resolve, reject) => {
    const child = spawn(command, args, { cwd, env, stdio: 'inherit' })
    child.on('error', reject)
    child.on('exit', (code, signal) => {
      if (code === 0) resolve()
      else reject(new Error(`${command} exited with ${code ?? signal}`))
    })
  })
}

const database = await new PostgreSqlContainer('postgres:17')
  .withDatabase('barbershop_e2e')
  .withUsername('barbershop_e2e')
  .withPassword(randomBytes(24).toString('hex'))
  .start()

try {
  const connection = [
    `Host=${database.getHost()}`,
    `Port=${database.getPort()}`,
    `Database=${database.getDatabase()}`,
    `Username=${database.getUsername()}`,
    `Password=${database.getPassword()}`,
  ].join(';')

  
  await run('dotnet', ['tool', 'restore'], backend, process.env)

  await run('dotnet', ['restore', 'Barbershop.Api'], backend, process.env)

  await run('dotnet', ['ef', 'database', 'update', '--project', 'Barbershop.Api'],
    backend, { ...process.env, ConnectionStrings__Barbershop: connection })

  await run(process.execPath, [playwright, 'test', ...process.argv.slice(2)],
    e2e, { ...process.env, BARBERSHOP_E2E_CONNECTION: connection })
} finally {
  await database.stop()
}
