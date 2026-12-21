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
using NF3e.Classes.Flags;
using NF3e.Classes.Informacoes;
using NF3e.Testes.Comum;
using NF3e.Utils.Extensoes;

namespace NF3e.Testes.Classes;

/// <summary>
/// Testes das particularidades do leiaute da NF3e (MOC Anexo I 1.00a e NTs da Reforma Tributária): grupos
/// intercalados do SCEE, choice detItemAnt/detItem, histórico de faturamento com 13 competências, IBS/CBS e
/// totais do DF-e, valores padrão dos grupos ICMS e casas decimais das tarifas.
/// </summary>
[TestClass]
public class LeiauteNF3eTestes
{
    [TestMethod("Dado um gConsumidor com duas energias alocadas e uma injetada, quando serializado, então os pares saem intercalados na ordem do schema")]
    public void DadoGConsumidorQuandoSerializadoEntaoParesIntercalados()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Completa();

        // Act
        var xml = NF3eDadosTeste.Preparar(nf3e).ObterXmlString();

        // Assert
        var consumidor = Regex.Match(xml, "<gConsumidor>(.*?)</gConsumidor>").Groups[1].Value;
        var tags = Regex.Matches(consumidor, "<([a-zA-Z]+)>").Cast<Match>().Select(m => m.Groups[1].Value).ToArray();
        CollectionAssert.AreEqual(new[] { "idAcessGer", "vPotInst", "tpFonteEnergia", "enerAloc", "tpPosTar", "enerAloc", "tpPosTar", "enerInjet", "tpPosTarInjet" }, tags);
        StringAssert.Contains(consumidor, "<vPotInst>5.500</vPotInst>");
        StringAssert.Contains(consumidor, "<enerAloc>100.500</enerAloc><tpPosTar>1</tpPosTar>");
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
    }

    [TestMethod("Dado um gConsumidor no XML, quando lido, então reconstrói as energias alocadas e injetadas com os postos tarifários")]
    public void DadoGConsumidorNoXmlQuandoLidoEntaoReconstroiEnergias()
    {
        // Arrange
        var xml = NF3eDadosTeste.Preparar(NF3eDadosTeste.Completa()).ObterXmlString();

        // Act
        var consumidor = ExtNF3e.CarregarDeXmlString(xml).infNF3e.gSCEE.gConsumidor.Single();

        // Assert
        Assert.AreEqual("UC0002", consumidor.idAcessGer);
        Assert.AreEqual(FonteEnergia.Solar, consumidor.tpFonteEnergia);
        Assert.AreEqual(2, consumidor.EnergiaAlocada.Count);
        Assert.AreEqual(PostoTarifario.ForaPonta, consumidor.EnergiaAlocada[1].tpPosTar);
        Assert.AreEqual(200m, consumidor.EnergiaAlocada[1].Energia);
        Assert.AreEqual(PostoTarifario.Unico, consumidor.EnergiaInjetada.Single().tpPosTar);
    }

    [TestMethod("Dado um gHistFat com 12 competências, quando validado, então o XSD exige exatamente 13 gGrandFat")]
    public void DadoHistoricoCom12CompetenciasQuandoValidadoEntaoXsdRecusa()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();
        nf3e.infNF3e.gANEEL.gHistFat[0].gGrandFat.RemoveAt(12);

        // Act
        var erros = SchemasTeste.ErrosDe(NF3eDadosTeste.Preparar(nf3e).ObterXmlString());

        // Assert
        StringAssert.Contains(erros, "gGrandFat");
    }

    [TestMethod("Dada uma NF3e sem gANEEL, quando validada, então o XSD recusa o documento")]
    public void DadaNF3eSemGAneelQuandoValidadaEntaoXsdRecusa()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Base();
        nf3e.infNF3e.gANEEL = null;

        // Act
        var erros = SchemasTeste.ErrosDe(NF3eDadosTeste.Preparar(nf3e).ObterXmlString());

        // Assert
        Assert.AreNotEqual(string.Empty, erros);
    }

    [TestMethod("Dada uma NF3e com IBS/CBS, quando serializada, então leva IBSCBS no item, IBSCBSTot e vTotDFe nos totais, copiados sem cálculo")]
    public void DadaNF3eComIbsCbsQuandoSerializadaEntaoLevaGruposDaReforma()
    {
        // Arrange
        var nf3e = NF3eDadosTeste.Completa();

        // Act
        var xml = NF3eDadosTeste.Preparar(nf3e).ObterXmlString();

        // Assert
        StringAssert.Contains(xml, "<IBSCBS><CST>000</CST><cClassTrib>000001</cClassTrib><gIBSCBS><vBC>127.50</vBC>");
        StringAssert.Contains(xml, "<vCBS>1.15</vCBS>");
        StringAssert.Contains(xml, "<IBSCBSTot><vBCIBSCBS>127.50</vBCIBSCBS>");
        StringAssert.Contains(xml, "</IBSCBSTot><vTotDFe>127.50</vTotDFe></total>");
        StringAssert.Contains(xml, "<gIBSCBS><vBC>127.50</vBC><vIBSUF>0.13</vIBSUF><vIBSMun>0.00</vIBSMun><vCBS>1.15</vCBS></gIBSCBS><gProc>");
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
    }

    [TestMethod("Dado um item de ajuste (detItemAnt) e um item novo (detItem), quando lidos, então cada det preenche só o seu grupo do choice")]
    public void DadoItensDeAjusteQuandoLidosEntaoChoicePreenchido()
    {
        // Arrange
        var xml = NF3eDadosTeste.Preparar(NF3eDadosTeste.Completa()).ObterXmlString();

        // Act
        var nfdet = ExtNF3e.CarregarDeXmlString(xml).infNF3e.NFdet[1];

        // Assert
        Assert.AreEqual(NF3eDadosTeste.ChaveReferenciada, nfdet.chNF3eAnt);
        Assert.IsNotNull(nfdet.det[0].detItemAnt);
        Assert.IsNull(nfdet.det[0].detItem);
        Assert.AreEqual(TipoAjusteNF3e.ItemSubstituido, nfdet.det[0].gAjusteNF3eAnt.tpAjuste);
        Assert.IsNull(nfdet.det[1].detItemAnt);
        Assert.AreEqual(IndicadorSimNF3e.Sim, nfdet.det[1].detItem.imposto.indSemCST);
    }

    [TestMethod("Dados os grupos ICMS, quando criados, então o CST já vem com o código do grupo")]
    public void DadosGruposIcmsQuandoCriadosEntaoCstPadrao()
    {
        // Arrange / Act / Assert
        Assert.AreEqual(SituacaoTributariaICMSNF3e.Cst00, new ICMS00().CST);
        Assert.AreEqual(SituacaoTributariaICMSNF3e.Cst10, new ICMS10().CST);
        Assert.AreEqual(SituacaoTributariaICMSNF3e.Cst20, new ICMS20().CST);
        Assert.AreEqual(SituacaoTributariaICMSNF3e.Cst40, new ICMS40().CST);
        Assert.AreEqual(SituacaoTributariaICMSNF3e.Cst51, new ICMS51().CST);
        Assert.AreEqual(SituacaoTributariaICMSNF3e.Cst60, new ICMS60().CST);
        Assert.AreEqual(SituacaoTributariaICMSNF3e.Cst90, new ICMS90().CST);
    }

    [TestMethod("Dada uma tarifa homologada, quando serializada, então sai com as 8 casas do TDec_0908")]
    public void DadaTarifaQuandoSerializadaEntaoOitoCasas()
    {
        // Arrange
        var tarifa = new GTarif { vTarifHom = 0.5m, vTarifAplic = 0.45m };

        // Act / Assert
        Assert.AreEqual("0.50000000", tarifa.ProxyvTarifHom);
        Assert.AreEqual("0.45000000", tarifa.ProxyvTarifAplic);
    }

    [TestMethod("Dado um valor unitário com mais de 10 casas, quando serializado, então lança em vez de arredondar")]
    public void DadoValorComMaisCasasQuandoSerializadoEntaoLanca()
    {
        // Arrange
        var prod = new ProdNF3e { vItem = 0.12345678901m };

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => _ = prod.ProxyvItem);
    }

    [TestMethod("Dado o XML do item de ajuste, quando desserializado e serializado de novo, então o XML é idêntico")]
    public void DadoXmlDeAjusteQuandoRelidoEntaoIdentico()
    {
        // Arrange
        var original = NF3eDadosTeste.Completa().infNF3e.NFdet[1];
        var xml = FuncoesXml.ClasseParaXmlString(original);

        // Act
        var lido = FuncoesXml.XmlStringParaClasse<NFdet>(xml);

        // Assert
        Assert.AreEqual(xml, FuncoesXml.ClasseParaXmlString(lido));
    }
}
