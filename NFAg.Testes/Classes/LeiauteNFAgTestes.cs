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
using System.Linq;
using System.Text.RegularExpressions;
using DFe.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFAg.Classes.Flags;
using NFAg.Classes.Informacoes;
using NFAg.Classes.Tributacao;
using NFAg.Testes.Comum;
using NFAg.Utils.Extensoes;

namespace NFAg.Testes.Classes;

/// <summary>
/// Testes das particularidades do leiaute da NFAg (MOC Anexo I 1.00l e NTs 2026.001, 2026.002 e 2026.004): choice do det
/// (gAgregadora), choice da medição (gMedida | tpMotNaoLeitura), choice do débito automático na fatura, IBS/CBS e totais do
/// DF-e, Simples Nacional, gAgencia, gQualiAgua e casas decimais.
/// </summary>
[TestClass]
public class LeiauteNFAgTestes
{
    [TestMethod("Dada uma NFAg mínima, quando preparada, então só leva os elementos obrigatórios e é válida no XSD")]
    public void DadaNFAgMinimaQuandoPreparadaEntaoValidaNoXsd()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Minima();

        // Act
        var xml = NFAgDadosTeste.Preparar(nfag).ObterXmlString();

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        foreach (var opcional in new[] { "<ligacao>", "<gSub>", "<gMed", "<gFatConjunto>", "<pgtoVinc>", "<gFat>", "<gAgencia>", "<gQualiAgua>", "<autXML>", "<infAdic>", "<infPAA>", "<gRespTec>", "<PIS>", "<COFINS>", "<gIBSCBS>" })
            Assert.IsFalse(xml.Contains(opcional), opcional);
        StringAssert.Contains(xml, "<IBSCBS><CST>410</CST><cClassTrib>410999</cClassTrib></IBSCBS>");
    }

    [TestMethod("Dada uma NFAg completa, quando serializada, então leva todos os grupos do leiaute na ordem do XSD")]
    public void DadaNFAgCompletaQuandoSerializadaEntaoTodosOsGruposNaOrdem()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Completa();

        // Act
        var xml = NFAgDadosTeste.Preparar(nfag).ObterXmlString();

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        var infNFAg = Regex.Match(xml, "<infNFAg [^>]*>(.*)</infNFAg>").Groups[1].Value;
        var grupos = Regex.Matches(infNFAg, "<(ide|emit|dest|ligacao|gSub|gMed|gFatConjunto|det|total|pgtoVinc|gFat|gAgencia|gQualiAgua|autXML|infAdic|infPAA|gRespTec)[ >]")
            .Cast<Match>().Select(m => m.Groups[1].Value).Distinct().ToArray();
        CollectionAssert.AreEqual(new[] { "ide", "emit", "dest", "ligacao", "gSub", "gMed", "gFatConjunto", "det", "total", "pgtoVinc", "gFat", "gAgencia", "gQualiAgua", "autXML", "infAdic", "infPAA", "gRespTec" }, grupos);
    }

    [TestMethod("Dada uma NFAg com IBS/CBS, quando serializada, então leva IBSCBS no item, IBSCBSTot e vTotDFe nos totais, copiados sem cálculo")]
    public void DadaNFAgComIbsCbsQuandoSerializadaEntaoLevaGruposDaReforma()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Completa();

        // Act
        var xml = NFAgDadosTeste.Preparar(nfag).ObterXmlString();

        // Assert
        StringAssert.Contains(xml, "<IBSCBS><CST>000</CST><cClassTrib>000001</cClassTrib><indDoacao>1</indDoacao><gIBSCBS><vBC>55.00</vBC>");
        StringAssert.Contains(xml, "<gALCZFMCBS><pAliqEfetRegCBS>0.90</pAliqEfetRegCBS><vTribRegCBS>0.50</vTribRegCBS></gALCZFMCBS><vCBS>0.45</vCBS>");
        StringAssert.Contains(xml, "<gTribSN><gIBSSN><pIBSSN>0.10</pIBSSN><vIBSSN>0.06</vIBSSN></gIBSSN><gCBSSN><pCBSSN>0.90</pCBSSN><vCBSSN>0.50</vCBSSN></gCBSSN></gTribSN><gEstornoCred>");
        StringAssert.Contains(xml, "<IBSCBSTot><vBCIBSCBS>55.00</vBCIBSCBS>");
        StringAssert.Contains(xml, "</IBSCBSTot><vTotDFe>95.00</vTotDFe></total>");
        StringAssert.Contains(xml, "<gIBSCBS><vBC>55.00</vBC><vIBSUF>0.06</vIBSUF><vIBSMun>0.00</vIBSMun><vCBS>0.50</vCBS></gIBSCBS><gProc>");
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
    }

    [TestMethod("Dada uma NFAg sem o grupo IBSCBS no item, quando validada, então o XSD da NFAg recusa (IBSCBS é obrigatório)")]
    public void DadaNFAgSemIbsCbsQuandoValidadaEntaoXsdRecusa()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        nfag.infNFAg.det[0].imposto.IBSCBS = null;

        // Act
        var erros = SchemasTeste.ErrosDe(NFAgDadosTeste.Preparar(nfag).ObterXmlString());

        // Assert
        StringAssert.Contains(erros, "IBSCBS");
    }

    [TestMethod("Dada uma NFAg agregadora, quando serializada e lida, então os itens usam só o ramo gAgregadora do choice e o XML é válido")]
    public void DadaNFAgAgregadoraQuandoSerializadaEntaoRamoGAgregadora()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Agregadora();

        // Act
        var xml = NFAgDadosTeste.Preparar(nfag).ObterXmlString();
        var det = ExtNFAg.CarregarDeXmlString(xml).infNFAg.det.Single();

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        StringAssert.Contains(xml, "<det nItem=\"1\" chNFAgAnt=\"" + NFAgDadosTeste.ChaveReferenciada + "\"><gAgregadora><cClass>0900101</cClass><vTotDFe>55.00</vTotDFe></gAgregadora></det>");
        Assert.IsNull(det.prod);
        Assert.IsNull(det.imposto);
        Assert.AreEqual(55m, det.gAgregadora.vTotDFe);
        Assert.AreEqual(TipoFaturamentoNFAg.Agregador, ExtNFAg.CarregarDeXmlString(xml).infNFAg.ide.tpFat);
    }

    [TestMethod("Dado um item com prod e gAgregadora ao mesmo tempo, quando validado, então o XSD recusa o choice duplo")]
    public void DadoItemComDoisRamosDoChoiceQuandoValidadoEntaoXsdRecusa()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        nfag.infNFAg.det[0].gAgregadora = new GAgregadoraNFAg { cClass = "0900101", vTotDFe = 1m };

        // Act
        var erros = SchemasTeste.ErrosDe(NFAgDadosTeste.Preparar(nfag).ObterXmlString());

        // Assert
        StringAssert.Contains(erros, "gAgregadora");
    }

    [TestMethod("Dados os itens da NFAg completa, quando lidos, então a medição usa gMedida ou tpMotNaoLeitura e os atributos do item anterior voltam")]
    public void DadosItensQuandoLidosEntaoChoiceDaMedicao()
    {
        // Arrange
        var xml = NFAgDadosTeste.Preparar(NFAgDadosTeste.Completa()).ObterXmlString();

        // Act
        var det = ExtNFAg.CarregarDeXmlString(xml).infNFAg.det;

        // Assert
        Assert.AreEqual(2, det.Count);
        Assert.IsNotNull(det[0].prod.gMedicao.gMedida);
        Assert.IsNull(det[0].prod.gMedicao.tpMotNaoLeitura);
        Assert.AreEqual(TipoGrandezaMedidaNFAg.AguaTratada, det[0].prod.gMedicao.gMedida.tpGrMed);
        Assert.IsNull(det[1].prod.gMedicao.gMedida);
        Assert.AreEqual(MotivoNaoLeituraNFAg.Consumidor, det[1].prod.gMedicao.tpMotNaoLeitura);
        Assert.AreEqual(NFAgDadosTeste.ChaveReferenciada, det[1].chNFAgAnt);
        Assert.AreEqual("1", det[1].nItemAnt);
        StringAssert.Contains(xml, "<gMedida><tpGrMed>01</tpGrMed>");
        StringAssert.Contains(xml, "<gMedicao><nMed>02</nMed><tpMotNaoLeitura>1</tpMotNaoLeitura></gMedicao>");
    }

    [TestMethod("Dada a fatura com débito automático e com banco/agência, quando serializada, então cada uma usa um ramo do choice e ambas são válidas")]
    public void DadaFaturaQuandoSerializadaEntaoChoiceDoDebito()
    {
        // Arrange
        var comDebito = NFAgDadosTeste.Preparar(NFAgDadosTeste.Base()).ObterXmlString();
        var comBanco = NFAgDadosTeste.Preparar(NFAgDadosTeste.Completa()).ObterXmlString();

        // Act
        var faturaDebito = Regex.Match(comDebito, "<gFat>.*</gFat>").Value;
        var faturaBanco = Regex.Match(comBanco, "<gFat>.*</gFat>").Value;

        // Assert
        StringAssert.Contains(faturaDebito, "<codDebAuto>123</codDebAuto>");
        Assert.IsFalse(faturaDebito.Contains("<codBanco>"));
        StringAssert.Contains(faturaBanco, "<codBanco>001</codBanco><codAgencia>1234</codAgencia><enderCorresp>");
        StringAssert.Contains(faturaBanco, "<gPIX><urlQRCodePIX>00020101021226</urlQRCodePIX></gPIX>");
        Assert.IsFalse(faturaBanco.Contains("<codDebAuto>"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(comDebito));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(comBanco));
    }

    [TestMethod("Dada a NFAg completa, quando serializada, então gAgencia e gQualiAgua saem com o histórico de consumo e a análise da água")]
    public void DadaNFAgCompletaQuandoSerializadaEntaoAgenciaEQualidadeDaAgua()
    {
        // Arrange
        var xml = NFAgDadosTeste.Preparar(NFAgDadosTeste.Completa()).ObterXmlString();

        // Act
        var lida = ExtNFAg.CarregarDeXmlString(xml).infNFAg;

        // Assert
        StringAssert.Contains(xml, "<gCons><CompetFat>202611</CompetFat><uMed>1</uMed><qtdDias>00030</qtdDias><medDiaria>0.3333</medDiaria><consumo>10.00</consumo><volFat>10.00</volFat></gCons><medMensal>10.00</medMensal>");
        StringAssert.Contains(xml, "<dEmissSelo>2026-12-01</dEmissSelo>");
        Assert.AreEqual("CLORO RESIDUAL", lida.gQualiAgua.gAnalise.Single().xItemAnalisado);
        Assert.AreEqual("202611", lida.gQualiAgua.CompetAnalise);
        Assert.AreEqual(new DateTime(2026, 12, 1), lida.gAgencia.dEmissSelo);
        Assert.AreEqual("98765432000198", lida.infPAA.CNPJPAA);
    }

    [TestMethod("Dado o idLigacao com 16 caracteres, quando validado, então o XSD recusa (pattern limitado a 15, embora maxLength seja 20)")]
    public void DadoIdLigacaoCom16CaracteresQuandoValidadoEntaoXsdRecusa()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        nfag.infNFAg.ligacao.idLigacao = new string('1', 16);

        // Act
        var erros = SchemasTeste.ErrosDe(NFAgDadosTeste.Preparar(nfag).ObterXmlString());

        // Assert
        StringAssert.Contains(erros, "idLigacao");
    }

    [TestMethod("Dado um valor unitário com mais de 10 casas, quando serializado, então lança em vez de arredondar")]
    public void DadoValorComMaisCasasQuandoSerializadoEntaoLanca()
    {
        // Arrange
        var prod = new ProdNFAg { vItem = 0.12345678901m };

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => _ = prod.ProxyvItem);
    }

    [TestMethod("Dados os decimais da medição e do IBS/CBS, quando serializados, então respeitam as casas mínimas de cada tipo do XSD")]
    public void DadosDecimaisQuandoSerializadosEntaoCasasDoXsd()
    {
        // Arrange
        var medida = new GMedidaNFAg { vMedAnt = 1000m, vConst = 1m };
        var ibsUf = new GIBSUF { pIBSUF = 0.1m, vIBSUF = 0.06m };
        var prod = new ProdNFAg { qFaturada = 10m, vItem = 5.1234567891m };

        // Act / Assert
        Assert.AreEqual("1000.00", medida.ProxyvMedAnt);
        Assert.AreEqual("1.00", medida.ProxyvConst);
        Assert.AreEqual("0.10", ibsUf.ProxypIBSUF);
        Assert.AreEqual("0.06", ibsUf.ProxyvIBSUF);
        Assert.AreEqual("10.00", prod.ProxyqFaturada);
        Assert.AreEqual("5.1234567891", prod.ProxyvItem);
    }

    [TestMethod("Dado o XML de um item completo, quando desserializado e serializado de novo, então o XML é idêntico")]
    public void DadoXmlDeItemQuandoRelidoEntaoIdentico()
    {
        // Arrange
        var original = NFAgDadosTeste.Completa().infNFAg.det[0];
        var xml = FuncoesXml.ClasseParaXmlString(original);

        // Act
        var lido = FuncoesXml.XmlStringParaClasse<DetNFAg>(xml);

        // Assert
        Assert.AreEqual(xml, FuncoesXml.ClasseParaXmlString(lido));
    }
}
