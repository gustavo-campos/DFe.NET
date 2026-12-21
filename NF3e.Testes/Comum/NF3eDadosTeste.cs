/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using NF3e.Classes.Flags;
using NF3e.Classes.Informacoes;
using NF3e.Classes.Tributacao;
using NF3e.Utils.Enderecos;
using NF3e.Utils.Extensoes;
using NF3eDocumento = NF3e.Classes.NF3e;

namespace NF3e.Testes.Comum;

/// <summary>
/// Monta NF3es de teste válidas contra o XSD do pacote PL_NF3E_1.00a_NT2026.004 RTC_1.02: uma mínima
/// (<see cref="Base"/>) e uma completa (<see cref="Completa"/>, com IBS/CBS, gSub, SCEE, medição, contingência
/// e os grupos opcionais).
/// </summary>
/// <remarks>
/// Os documentos não têm Id, cDV, QR Code nem assinatura: esses campos são preenchidos pelas extensões
/// (<see cref="ExtNF3e"/>) ou por <c>ServicosNF3e.Preparar</c>.
/// </remarks>
internal static class NF3eDadosTeste
{
    /// <summary>Chave usada nas referências a documentos anteriores (gSub, gJudic, refDFeAnt etc.).</summary>
    public const string ChaveReferenciada = "43261212345678000190660010000000011000000010";

    /// <summary>CNPJ do emitente de teste.</summary>
    public const string CnpjEmitente = "12345678000190";

    /// <summary>Data de emissão das NF3es de teste.</summary>
    public static readonly DateTimeOffset DataEmissao = new DateTimeOffset(2026, 12, 15, 10, 30, 0, TimeSpan.FromHours(-3));

    /// <summary>NF3e mínima de um emitente do RS, em homologação, emissão normal.</summary>
    /// <returns>A NF3e sem Id, QR Code e assinatura.</returns>
    public static NF3eDocumento Base()
    {
        return new NF3eDocumento
        {
            infNF3e = new InfNF3e
            {
                versao = "1.00",
                ide = new IdeNF3e
                {
                    cUF = Estado.RS, tpAmb = TipoAmbiente.Homologacao, mod = ModeloDocumento.NF3e, serie = 1, nNF = 1,
                    cNF = "1000000", dhEmi = DataEmissao, tpEmis = TipoEmissaoNF3e.Normal, nSiteAutoriz = 0,
                    cMunFG = "4314902", finNF3e = FinalidadeNF3e.Normal, verProc = "Teste 1.0"
                },
                emit = new EmitNF3e
                {
                    CNPJ = CnpjEmitente, IE = "0123456789", xNome = "DISTRIBUIDORA TESTE",
                    enderEmit = new EnderecoNF3e { xLgr = "RUA A", nro = "100", xBairro = "CENTRO", cMun = "4314902", xMun = "PORTO ALEGRE", CEP = "90000000", UF = Estado.RS }
                },
                dest = new DestNF3e
                {
                    xNome = "CLIENTE TESTE", CPF = "12345678909", indIEDest = IndicadorIEDestinatarioNF3e.NaoContribuinte,
                    enderDest = new EnderecoNF3e { xLgr = "RUA B", nro = "1", xBairro = "BAIRRO", cMun = "4314902", xMun = "PORTO ALEGRE", CEP = "90000001", UF = Estado.RS }
                },
                acessante = new AcessanteNF3e
                {
                    idAcesso = "UC0001", tpAcesso = TipoAcessante.Cativo, tpClasse = ClasseConsumo.Residencial,
                    tpSubClasse = SubclasseConsumo.Residencial, tpFase = TipoFase.Monofasico, tpGrpTensao = GrupoTensao.B1Residencial,
                    tpModTar = ModalidadeTarifaria.ConvencionalMonomia, latGPS = "-30.034647", longGPS = "-51.217658"
                },
                NFdet = new List<NFdet>
                {
                    new NFdet
                    {
                        det = new List<DetNF3e>
                        {
                            new DetNF3e
                            {
                                nItem = 1,
                                detItem = new DetItem
                                {
                                    prod = new ProdNF3e
                                    {
                                        indOrigemQtd = OrigemQuantidade.Medido, cProd = "P1", xProd = "CONSUMO DE ENERGIA", cClass = "0601501",
                                        CFOP = "5258", uMed = UnidadeMedidaItemNF3e.kWh, qFaturada = 150m, vItem = 0.85m, vProd = 127.50m
                                    },
                                    imposto = new ImpostoNF3e
                                    {
                                        ICMS00 = new ICMS00 { vBC = 127.50m, pICMS = 25m, vICMS = 31.88m },
                                        PIS = new PISNF3e { CST = SituacaoTributariaPISCOFINSNF3e.TributavelAliquotaBasica, vBC = 127.50m, pPIS = 0.65m, vPIS = 0.83m },
                                        COFINS = new COFINSNF3e { CST = SituacaoTributariaPISCOFINSNF3e.TributavelAliquotaBasica, vBC = 127.50m, pCOFINS = 3m, vCOFINS = 3.83m }
                                    }
                                }
                            }
                        }
                    }
                },
                total = new TotalNF3e
                {
                    vProd = 127.50m,
                    ICMSTot = new ICMSTotNF3e { vBC = 127.50m, vICMS = 31.88m },
                    vRetTribTot = new VRetTribTotNF3e(),
                    vCOFINS = 3.83m, vPIS = 0.83m, vNF = 127.50m
                },
                gFat = new GFatNF3e
                {
                    CompetFat = "202612", dVencFat = new DateTime(2027, 1, 10), dProxLeitura = new DateTime(2027, 1, 15),
                    codBarras = "12345678901234567890", codDebAuto = "123"
                },
                gANEEL = new GANEEL
                {
                    gHistFat = new List<GHistFat>
                    {
                        new GHistFat
                        {
                            xGrandFat = "CONSUMO KWH",
                            gGrandFat = Enumerable.Range(0, 13).Select(i => new GGrandFat
                            {
                                CompetFat = new DateTime(2025, 12, 1).AddMonths(i).ToString("yyyyMM"), vFat = 150m, uMed = UnidadeMedidaNF3e.kWh, qtdDias = "30"
                            }).ToList()
                        }
                    }
                }
            }
        };
    }

    /// <summary>
    /// NF3e com os grupos opcionais preenchidos: contingência off-line, compra governamental, gSub, gJudic,
    /// grandezas contratadas, medidores, SCEE (energia alocada e injetada), tarifas, bandeiras, medição,
    /// IBS/CBS, gProcRef, gContab, item de ajuste, pgtoVinc, autXML, infAdic e gRespTec.
    /// </summary>
    /// <returns>A NF3e sem Id, QR Code e assinatura.</returns>
    public static NF3eDocumento Completa()
    {
        var d = Base();
        var inf = d.infNF3e;
        inf.ide.tpEmis = TipoEmissaoNF3e.ContingenciaOffLine;
        inf.ide.finNF3e = FinalidadeNF3e.Substituicao;
        inf.ide.dhCont = new DateTimeOffset(2026, 12, 15, 9, 0, 0, TimeSpan.FromHours(-3));
        inf.ide.xJust = "JUSTIFICATIVA DE CONTINGENCIA";
        inf.ide.gCompraGov = new CompraGovReduzido { tpEnteGov = TipoEnteGovernamental.Municipios, pRedutor = 10.5m, tpOperGov = TipoOperacaoGovernamental.FornecimentoPagamentoRealizado, refDFeAnt = new List<string> { ChaveReferenciada } };
        inf.ide.tpPagAnt = TipoPagamentoAntecipadoNF3e.FornecimentoPagamentoRealizadoAnteriormente;
        inf.emit.xFant = "FANTASIA";
        inf.emit.ISUFEmit = "12345678";
        inf.emit.enderEmit.fone = "5133334444";
        inf.emit.enderEmit.email = "a@b.com.br";
        inf.dest.IE = "ISENTO";
        inf.dest.cNIS = "123456789012345";
        inf.dest.xNomeAdicional = "CONJUGE";
        inf.acessante.idCodCliente = "CLI0001";
        inf.acessante.xNomeUC = "CASA";
        inf.acessante.codRoteiroLeitura = "ROTEIRO 1";
        inf.gSub = new GSubNF3e { chNF3e = ChaveReferenciada, motSub = MotivoSubstituicaoNF3e.ErroLeitura };
        inf.gJudic = new GJudicNF3e { chNF3e = ChaveReferenciada };
        inf.gGrContrat = new List<GGrContrat> { new GGrContrat { nContrat = "01", tpGrContrat = GrandezaContratada.Demanda, tpPosTar = PostoTarifario.Ponta, qUnidContrat = 50.123456m } };
        inf.gMed = new List<GMed> { new GMed { nMed = "01", idMedidor = "MED001", dMedAnt = new DateTime(2026, 11, 15), dMedAtu = new DateTime(2026, 12, 15) } };
        inf.gSCEE = new GSCEE
        {
            tpPartComp = TipoParticipacaoCompensacao.AutoconsumoRemoto,
            gConsumidor = new List<GConsumidor>
            {
                new GConsumidor
                {
                    idAcessGer = "UC0002", vPotInst = 5.5m, tpFonteEnergia = FonteEnergia.Solar,
                    EnergiaAlocada = new List<EnergiaPostoTarifario> { new EnergiaPostoTarifario { Energia = 100.5m, tpPosTar = PostoTarifario.Ponta }, new EnergiaPostoTarifario { Energia = 200m, tpPosTar = PostoTarifario.ForaPonta } },
                    EnergiaInjetada = new List<EnergiaPostoTarifario> { new EnergiaPostoTarifario { Energia = 50m, tpPosTar = PostoTarifario.Unico } }
                }
            },
            gSaldoCred = new List<GSaldoCred> { new GSaldoCred { tpPosTar = PostoTarifario.Unico, vSaldAnt = 10m, vCredExpirado = 0m, vSaldAtual = 20m, vCredExpirar = 5m, CompetExpirar = "202701" } }
        };

        var item = inf.NFdet[0].det[0].detItem;
        item.gTarif = new List<GTarif>
        {
            new GTarif
            {
                dIniTarif = new DateTime(2026, 11, 15), dFimTarif = new DateTime(2026, 12, 15), tpAto = TipoAtoANEEL.REH, nAto = "3000", anoAto = "2026",
                tpTarif = TipoTarifa.TE, cPosTarif = PostoTarifarioCompleto.Unico, uMed = UnidadeMedidaTarifa.kWh, vTarifHom = 0.5m, vTarifAplic = 0.45m,
                motDifTarif = MotivoDiferencaTarifa.DescontoTarifario
            }
        };
        item.gAdBand = new List<GAdBand> { new GAdBand { dIniAdBand = new DateTime(2026, 11, 15), dFimAdBand = new DateTime(2026, 12, 15), tpBand = TipoBandeira.Amarela, vAdBand = 2.5m } };
        item.prod.gMedicao = new GMedicao
        {
            nMed = "01",
            gMedida = new GMedida { tpGrMed = GrandezaMedida.EnergiaAtiva, cPosTarif = PostoTarifarioCompleto.Unico, uMed = UnidadeMedidaNF3e.kWh, vMedAnt = 1000m, vMedAtu = 1150m, vConst = 1m, vMed = 150m, pPerdaTran = 2.5m, vMedPerdaTran = 3.75m }
        };
        item.prod.vItemLiq = 0.6375m;
        item.prod.vProdLiq = 95.625m;
        item.prod.gPagAntecipado = new GPagAntecipadoNF3e { chDFePagAnt = ChaveReferenciada, nItemPagAnt = "1" };
        item.imposto.ICMS00.pFCP = 2.1234m;
        item.imposto.ICMS00.vFCP = 2.55m;
        item.imposto.PISEfet = new PISEfet { vBCPISEfet = 127.50m, pPISEfet = 0.65m, vPISEfet = 0.83m };
        item.imposto.COFINSEfet = new COFINSEfet { vBCCOFINSEfet = 127.50m, pCOFINSEfet = 3m, vCOFINSEfet = 3.83m };
        item.imposto.retTrib = new RetTribNF3e { vRetPIS = 0.83m, vRetCofins = 3.83m, vRetCSLL = 1m, vBCIRRF = 127.5m, vIRRF = 1.5m };
        item.imposto.IBSCBS = new TribNF3e
        {
            CST = "000", cClassTrib = "000001",
            gIBSCBS = new CIBS
            {
                vBC = 127.50m,
                gIBSUF = new GIBSUF { pIBSUF = 0.1m, gDif = new Dif { pDif = 1m, vDif = 0.01m }, gDevTrib = new DevTrib { pDevTrib = 1m, vDevTrib = 0.01m }, gRed = new Red { pRedAliq = 10m, pAliqEfet = 0.09m }, vIBSUF = 0.13m },
                gIBSMun = new GIBSMun { pIBSMun = 0m, vIBSMun = 0m },
                vIBS = 0.13m,
                gCBS = new GCBS { pCBS = 0.9m, vCBS = 1.15m },
                gTribRegular = new TribRegular { CSTReg = "000", cClassTribReg = "000001" }
            },
            gEstornoCred = new EstornoCred()
        };
        item.gProcRef = new GProcRef
        {
            vItem = 0.85m, qFaturada = 150m, vProd = 127.50m, indDevolucao = IndicadorSimNF3e.Sim, vBC = 127.5m, pICMS = 25m, vICMS = 31.88m,
            gIBSCBS = new GIBSCBSProcRef { vBC = 127.5m, vIBSUF = 0.13m, vIBSMun = 0m, vCBS = 1.15m },
            gProc = new List<GProcNF3e> { new GProcNF3e { tpProc = TipoProcessoNF3e.JusticaFederal, nProcesso = "123" } }
        };
        item.gContab = new List<GContab> { new GContab { cContab = "123456789", xContab = "RECEITA DE ENERGIA", vContab = 127.5m, tpLanc = TipoLancamentoContabil.Credito } };
        item.infAdProd = "INFO ADICIONAL";

        inf.NFdet.Add(new NFdet
        {
            chNF3eAnt = ChaveReferenciada,
            det = new List<DetNF3e>
            {
                new DetNF3e
                {
                    nItem = 2,
                    gAjusteNF3eAnt = new GAjusteNF3eAnt { tpAjuste = TipoAjusteNF3e.ItemSubstituido, motAjuste = MotivoAjusteNF3e.ErroLeitura },
                    detItemAnt = new DetItemAnt { nItemAnt = "1", vItem = 0.85m, qFaturada = 150m, vProd = 127.5m, cClass = "0601501", vBC = 127.5m, pICMS = 25m, vICMS = 31.88m, retTrib = new RetTribNF3e(), indDevolucao = IndicadorSimNF3e.Sim }
                },
                new DetNF3e
                {
                    nItem = 3,
                    detItem = new DetItem
                    {
                        nItemAnt = "2",
                        prod = new ProdNF3e { indOrigemQtd = OrigemQuantidade.SemQuantidade, cProd = "P2", xProd = "CONTRIBUICAO ILUMINACAO PUBLICA", cClass = "0804001", uMed = UnidadeMedidaItemNF3e.UN, qFaturada = 1m, vItem = 10m, vProd = 10m },
                        imposto = new ImpostoNF3e { indSemCST = IndicadorSimNF3e.Sim }
                    }
                },
                new DetNF3e { nItem = 4, detItem = ItemComImposto("P3", new ImpostoNF3e { ICMS10 = new ICMS10 { vBCST = 1m, pICMSST = 18m, vICMSST = 0.18m, pFCPST = 2m, vFCPST = 0.02m } }) },
                new DetNF3e { nItem = 5, detItem = ItemComImposto("P4", new ImpostoNF3e { ICMS20 = new ICMS20 { pRedBC = 10m, vBC = 0.9m, pICMS = 1m, vICMS = 0.01m, vICMSDeson = 0m, cBenef = "RS12345678" } }) },
                new DetNF3e { nItem = 6, detItem = ItemComImposto("P5", new ImpostoNF3e { ICMS40 = new ICMS40 { CST = SituacaoTributariaICMSNF3e.Cst41 } }) },
                new DetNF3e { nItem = 7, detItem = ItemComImposto("P6", new ImpostoNF3e { ICMS51 = new ICMS51() }) },
                new DetNF3e { nItem = 8, detItem = ItemComImposto("P7", new ImpostoNF3e { ICMS60 = new ICMS60 { vBCSTRet = 1m, pICMSSTRet = 18m, vICMSSTRet = 0.18m } }) },
                new DetNF3e { nItem = 9, detItem = ItemComImposto("P8", new ImpostoNF3e { ICMS90 = new ICMS90 { vBC = 1m, pICMS = 1m, vICMS = 0.01m, vICMSDeson = 0m, cBenef = "RS123456", pFCP = 1m, vFCP = 0m } }) },
                new DetNF3e { nItem = 10, detItem = ItemComImposto("P9", new ImpostoNF3e { gICMSPrevistoPagtoAntecip = new GICMSPrevistoPagtoAntecip { vICMSPrevisto = 0m } }) }
            }
        });

        inf.total.vProdLiq = 95.63m;
        inf.total.IBSCBSTot = new IBSCBSTot
        {
            vBCIBSCBS = 127.50m,
            gIBS = new GIBSTot { gIBSUF = new GIBSUFTot { vIBSUF = 0.13m }, gIBSMun = new GIBSMunTot(), vIBS = 0.13m },
            gCBS = new GCBSTot { vCBS = 1.15m },
            gEstornoCred = new GEstornoCredTot()
        };
        inf.total.vTotDFe = 127.50m;
        inf.pgtoVinc = new PgtoVincNF3e { pgto = new List<PagamentoRTC> { new PagamentoRTC { nPag = "1", idTransacao = "TX1", tpMeioPgto = "17", CNPJReceb = CnpjEmitente, CNPJBasePSP = "12345678" } } };
        inf.gFat.dApresFat = new DateTime(2026, 12, 16);
        inf.gFat.nFat = "123456";
        inf.gFat.codDebAuto = null;
        inf.gFat.codBanco = "001";
        inf.gFat.codAgencia = "1234";
        inf.gFat.enderCorresp = inf.emit.enderEmit;
        inf.gFat.gPIX = new GPIXNF3e { urlQRCodePIX = "00020101021226" };
        inf.autXML = new List<AutXMLNF3e> { new AutXMLNF3e { CNPJ = CnpjEmitente }, new AutXMLNF3e { CPF = "12345678909" } };
        inf.infAdic = new InfAdicNF3e { infAdFisco = "FISCO", infCpl = new List<string> { "CPL1", "CPL2" } };
        inf.gRespTec = new RespTecNF3e { CNPJ = CnpjEmitente, xContato = "CONTATO", email = "x@y.com.br", fone = "5133334444", idCSRT = "001", hashCSRT = "AAECAwQFBgcICQoLDA0ODxAREhM=" };
        return d;
    }

    /// <summary>
    /// Gera a chave, o QR Code (da UF/ambiente da NF3e) e a assinatura, como faz o emissor antes do envio.
    /// </summary>
    /// <param name="nf3e">NF3e a preparar.</param>
    /// <returns>A própria NF3e, pronta para serializar.</returns>
    public static NF3eDocumento Preparar(NF3eDocumento nf3e)
    {
        var ide = nf3e.infNF3e.ide;
        nf3e.GerarChave();
        nf3e.AdicionarQrCode(EnderecadorNF3e.ObterUrls(ide.cUF, ide.tpAmb).QrCode, CertificadoTeste.Certificado);
        nf3e.Assinar(CertificadoTeste.Certificado);
        return nf3e;
    }

    private static DetItem ItemComImposto(string codigo, ImpostoNF3e imposto)
    {
        return new DetItem
        {
            prod = new ProdNF3e { indOrigemQtd = OrigemQuantidade.Calculada, cProd = codigo, xProd = "ITEM " + codigo, cClass = "0601501", uMed = UnidadeMedidaItemNF3e.kWh, qFaturada = 1m, vItem = 1m, vProd = 1m },
            imposto = imposto
        };
    }
}
