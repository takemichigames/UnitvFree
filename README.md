# TAKEMICHI STORE

Instalador e loja de aplicativos para TVs Samsung (Tizen), para Android.
By **Takemichi Games**.

Grupo no Telegram: https://t.me/takemichistore

## O que é

A Takemichi Store encontra a sua TV Samsung na rede, prepara o certificado
com a sua conta Samsung, assina o pacote e instala o aplicativo na TV —
tudo pelo celular, sem precisar de computador nem do Tizen Studio.

## Telas

- **Instalar** — a loja, só com os nossos aplicativos (o VIVA TV em
  destaque) e a opção **Instalar arquivo .wgt/.tpk** para você adicionar
  os seus próprios pacotes. Nada de catálogo de terceiros.
- **Na TV** — aplicativos instalados na TV e armazenamento.
- **Controle** — controle remoto da TV pelo celular, no layout do
  controle físico Samsung (ligar/fonte, teclado numérico, VOL/CH,
  direcional com OK, Voltar/Sair, botões coloridos A/B/C/D).
- **Ajustes** — conta Samsung, certificado, TV padrão, instalar arquivo
  e o grupo no Telegram.

Visual limpo e profissional: fundo escuro fosco, verde plano só nos
destaques, sem neon.

## Como compilar

Pré-requisitos: .NET SDK 10 com o workload `maui-android`, JDK 17 e o
Android SDK (platform 36, build-tools 36.0.0).

```bash
dotnet publish Apps2Samsung.Mobile/Apps2Samsung.Mobile.csproj \
  -c Release -f net10.0-android \
  -p:AndroidPackageFormat=apk \
  -o publish/takemichi-v1
```

O APK assinado sai em `publish/takemichi-v1/`. Para distribuir, assine com
a sua keystore Android (`-p:AndroidKeyStore=true
-p:AndroidSigningKeyStore=...`).

> Nota: os arquivos binários (ícone do app, splash, logo interna e fontes
> em `Apps2Samsung.Mobile/Resources/`) são gerados a partir da logo oficial
> da Takemichi Store e não estão nesta primeira subida do código-fonte.
> Os namespaces internos `Apps2Samsung.*` foram mantidos de propósito,
> para facilitar sincronizar com o projeto original.

## Créditos e licença

Baseado no [Apps2Samsung](https://github.com/Apps2Samsung/Apps2Samsung)
(código aberto, GPL-3.0) — obrigado aos autores originais. Este projeto
mantém os avisos de copyright e o `NOTICE.md` originais.

Licença: **GPL-3.0** (veja o arquivo [LICENSE](LICENSE)).
