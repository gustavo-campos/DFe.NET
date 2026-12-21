# NF3e - Nota Fiscal de Energia Elétrica Eletrônica (modelo 66)

Pacote NuGet: `Cosmospro.Net.NF3e` (projetos `NF3e.Classes`, `NF3e.Utils`, `NF3e.Wsdl` e `NF3e.Servicos`).
Testes: `NF3e.Testes` (MSTest).

A biblioteca é "carteiro": escreve no XML os valores informados, sem calcular nem arredondar. Um valor com mais
casas decimais do que o tipo do leiaute permite gera `InvalidOperationException` (ver `FormatacaoDecimal`).

## Referências normativas

Documentos baixados do Portal da NF3e (https://dfe-portal.svrs.rs.gov.br/NF3E) em 18/12/2026.

| Documento | Uso na biblioteca |
|-----------|-------------------|
| MOC NF3e 1.00a, Visão Geral | Chave de acesso (§2.1.3), padrões de mensagem SOAP 1.2 e `nf3eDadosMsg` (§3.4), eventos (§3.6 e cap. 5), SEFAZ virtual (§3.8), webservices (cap. 4), QR Code (cap. 9) |
| MOC NF3e 1.00a, Anexo I (Leiaute e Regras de Validação) | Numeração `#n` dos campos citada nos comentários das classes |
| MOC NF3e 1.00a, Anexo II (DANF3E) | Leiaute do documento auxiliar (fora do escopo desta biblioteca; usado pelo emissor) |
| NT 2024.001 v1.00 | cBenef e FCP nos grupos ICMS60/ICMS90 |
| NT 2024.002 v1.01 | Desativação da recepção de lotes: só existe a recepção síncrona (`NF3eRecepcaoSinc`) |
| NT 2025.001 RTC v1.14a | Grupos do IBS e da CBS (`IBSCBS`, `IBSCBSTot`, `vTotDFe`), compras governamentais (`gCompraGov`), energia injetada no SCEE, subclasse 29 |
| NT 2026.001 RTC v1.01 | Vinculação de pagamento (`pgtoVinc`) e eventos 110300/110301 |
| NT 2026.002 v1.01 | Numeração dos campos do IBS/CBS (seção 4), `ISUFEmit`, antecipação de pagamento (`tpPagAnt`, `gPagAntecipado`) |
| NT 2026.004 v1.02 | Valores líquidos (`vItemLiq`, `vProdLiq`), `gICMSPrevistoPagtoAntecip`, IBS/CBS no `gProcRef`, regra do `vTotDFe` |

Schemas embutidos: pacote `PL_NF3E_1.00a_NT2026.004 RTC_1.02` (publicado em 02/12/2026), em `NF3e.Utils/Schemas`.

## Autorizadores e endereços

Fonte: Portal da NF3e, página "Serviços". MG, MS, MT e PR têm autorizador próprio; as demais UFs usam a SVRS.

| Autorizador | Recepção síncrona (produção) | Observação |
|-------------|------------------------------|------------|
| MG | `https://nf3e.fazenda.mg.gov.br/nf3e/services/NF3eRecepcaoSinc` | QR Code: `https://portalsped.fazenda.mg.gov.br/portalnf3e/sistema/qrcode.xhtml` (o portal publica só a URL de produção) |
| MS | `https://nf3e.sefaz.ms.gov.br/ws/NF3eRecepcaoSinc` | QR Code: `https://www.dfe.ms.gov.br/nf3e/qrcode` (consulta pública da SEFAZ-MS, mesma URL nos dois ambientes; o portal da SVRS traz, por engano, o `?wsdl` da recepção) |
| MT | `https://nfe.sefaz.mt.gov.br/nf3ews/services/NF3eRecepcao` | Nomes próprios nas URLs e nos namespaces: `NF3eRecepcao`, `NF3eConsultaNF` |
| PR | `https://nf3e.fazenda.pr.gov.br/nf3e/NF3eRecepcaoSinc` | QR Code não publicado e sem página pública da SEFAZ-PR: usa-se o da SVRS, como o ACBr (`ACBrNF3eServicos.ini`). Sem confirmação oficial |
| SVRS | `https://nf3e.svrs.rs.gov.br/ws/nf3eRecepcaoSinc/nf3eRecepcaoSinc.asmx` | QR Code: `https://dfe-portal.svrs.rs.gov.br/nf3e/qrCode` |
| SC (QR Code) | webservices da SVRS | QR Code: `https://sat.sef.sc.gov.br/nf3e/consulta` (homologação: `sathomologa`) |

Os endereços de homologação estão em `EnderecadorNF3e`. Para outros endereços, informe `ConfiguracaoServicoNF3e.Urls`.

## Webservices (SOAP 1.2)

| Serviço | Operação | Corpo |
|---------|----------|-------|
| NF3eRecepcaoSinc | `nf3eRecepcao` | NF3e assinada, GZip + Base64 |
| NF3eConsulta | `nf3eConsultaNF` | `consSitNF3e` |
| NF3eStatusServico | `nf3eStatusServicoNF` | `consStatServNF3e` |
| NF3eRecepcaoEvento | `nf3eRecepcaoEvento` | `eventoNF3e` assinado |

Namespace: `http://www.portalfiscal.inf.br/nf3e/wsdl/{Servico}`; soapAction: `{namespace}/{operacao}`. Os WSDLs
oficiais da SVRS estão em `NF3e.Wsdl/Wsdl`. Nem todo autorizador publica os mesmos nomes. Os valores abaixo foram
conferidos nos `?wsdl` de homologação e produção em 21/12/2026, e o `EnderecadorNF3e` os informa em
`UrlNF3e.Contrato*` (`ContratoSoapNF3e`):

| Autorizador | Recepção | Consulta | Status | Eventos |
|-------------|----------|----------|--------|---------|
| SVRS, MS | `NF3eRecepcaoSinc/nf3eRecepcao` | `NF3eConsulta/nf3eConsultaNF` | `NF3eStatusServico/nf3eStatusServicoNF` | `NF3eRecepcaoEvento/nf3eRecepcaoEvento` |
| MG, PR | `NF3eRecepcaoSinc/NF3eRecepcao` | `NF3eConsulta/NF3eConsultaNF` | `NF3eStatusServico/NF3eStatusServicoNF` | `NF3eRecepcaoEvento/NF3eRecepcaoEvento` |
| MT | `NF3eRecepcao/nf3eRecepcao` | `NF3eConsultaNF/nf3eConsultaNF` | igual à SVRS | igual à SVRS |

Ao informar `ConfiguracaoServicoNF3e.Urls`, os contratos nulos usam o padrão da SVRS.

## Uso

```csharp
var configuracao = new ConfiguracaoServicoNF3e
{
    cUF = Estado.MG,
    tpAmb = TipoAmbiente.Homologacao,
    Certificado = certificado,   // X509Certificate2 com chave privada
    TimeOut = 30000              // milissegundos
};

using var servicos = new ServicosNF3e(configuracao);

// Gera a chave, o QR Code, assina, valida no XSD e envia (recepção síncrona).
var retorno = await servicos.AutorizarAsync(nf3e);
if (retorno.Autorizada)
    Gravar(retorno.ProcXml);        // nf3eProc

var situacao = await servicos.ConsultarSituacaoAsync(chave);
var status = await servicos.ConsultarStatusServicoAsync();
var cancelamento = await servicos.CancelarAsync(chave, cnpj, nProt, "Justificativa com 15 caracteres ou mais");
var vinculo = await servicos.VincularPagamentoAsync(chave, cnpj, nProt, new PagamentoRTC { /* ... */ });
```

`ValidarSchemas` (padrão `true`) valida todo XML enviado contra o XSD; erros geram `ValidacaoSchemaNF3eException`.

## Particularidades do leiaute

- `gConsumidor` (SCEE) repete os pares `enerAloc`/`tpPosTar` e `enerInjet`/`tpPosTarInjet` intercalados. A classe
  implementa `IXmlSerializable`; use `EnergiaAlocada` e `EnergiaInjetada`.
- `det` tem o choice `detItemAnt` (item da NF3e anterior, em ajustes) ou `detItem`.
- `gANEEL/gHistFat/gGrandFat` exige exatamente 13 competências.
- O `nItem` é único em toda a NF3e, não só dentro de cada `NFdet`.
- `latGPS`/`longGPS` são texto (6 casas decimais, com sinal), copiados como informados.
- `vTotDFe`: a NT 2026.004 define `vNF + vIBS + vCBS`, exceto em 2026, quando é igual a `vNF`. A biblioteca não
  calcula: grava o valor informado.

## Testes de integração

`NF3e.Testes/Integracao/HomologacaoSvrsTestes.cs` consulta o status da SVRS em homologação. Só roda com as variáveis
de ambiente `NFSE_HOMOLOG_CERT_PATH` (caminho do PFX) e `NFSE_HOMOLOG_CERT_SENHA`; sem elas fica inconclusivo.
