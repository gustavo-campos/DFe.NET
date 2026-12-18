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
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NF3e.Classes.Flags;
using NF3e.Classes.Servicos.Autorizacao;
using NF3e.Classes.Servicos.Consulta;
using NF3e.Classes.Servicos.Evento;
using NF3e.Classes.Servicos.Status;
using NF3e.Testes.Comum;
using NF3e.Utils.Extensoes;
using NF3e.Utils.Xml;

namespace NF3e.Testes.Classes.Servicos;

/// <summary>
/// Testes de serialização de ida e volta das classes dos serviços da NF3e (retNF3e, retConsSitNF3e com
/// procEventoNF3e, retEventoNF3e, retConsStatServNF3e e eventoNF3e), inclusive códigos de evento e de órgão
/// fora das enumerações.
/// </summary>
[TestClass]
public class SerializacaoServicosTestes
{
    private static string RetConsSitComEvento()
    {
        var evento = EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var retEvento = RetornosSefazTeste.RetEventoNF3e(EventoDadosTeste.Chave);
        var protNF3e = ComposicaoXmlNF3e.ExtrairElemento(RetornosSefazTeste.RetNF3e(EventoDadosTeste.Chave), "protNF3e");
        return "<retConsSitNF3e xmlns=\"http://www.portalfiscal.inf.br/nf3e\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>RS20240708154558</verAplic><cStat>101</cStat>"
             + "<xMotivo>Cancelamento de NF3e homologado</xMotivo><cUF>43</cUF>" + protNF3e
             + "<procEventoNF3e versao=\"1.00\">" + evento + retEvento + "</procEventoNF3e></retConsSitNF3e>";
    }

    [TestMethod("Dada a rejeição real de MG, quando desserializada e serializada de novo, então os campos são preservados")]
    public void DadaRejeicaoRealDeMgQuandoIdaEVoltaEntaoPreservaCampos()
    {
        // Arrange
        var xml = RetornosSefazTeste.RejeicaoMg231;

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetNF3e>(xml);
        var novamente = FuncoesXml.XmlStringParaClasse<RetNF3e>(FuncoesXml.ClasseParaXmlString(ret));

        // Assert
        foreach (var r in new[] { ret, novamente })
        {
            Assert.AreEqual("1.00", r.versao);
            Assert.AreEqual(TipoAmbiente.Homologacao, r.tpAmb);
            Assert.AreEqual(Estado.MG, r.cUF);
            Assert.AreEqual("W-1.11.14", r.verAplic);
            Assert.AreEqual(231, r.cStat);
            Assert.AreEqual("Rejeição: IE do emitente não vinculada ao CNPJ", r.xMotivo);
            Assert.AreEqual(RetornosSefazTeste.ChaveRejeicaoMg, r.protNF3e.infProt.chNF3e);
            Assert.AreEqual("2FJZQCV9wYNPoBhgq/ud6AL6o20=", r.protNF3e.infProt.digVal);
            Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 9, 36, 31, TimeSpan.FromHours(-3)), r.protNF3e.infProt.dhRecbto);
            Assert.IsNull(r.protNF3e.infProt.nProt);
        }
    }

    [TestMethod("Dado um retNF3e serializado a partir da classe, quando validado, então atende ao XSD")]
    public void DadoRetNF3eSerializadoQuandoValidadoEntaoAtendeAoXsd()
    {
        // Arrange
        var ret = FuncoesXml.XmlStringParaClasse<RetNF3e>(RetornosSefazTeste.RetNF3e(EventoDadosTeste.Chave));

        // Act
        var xml = FuncoesXml.ClasseParaXmlString(ret);

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
    }

    [TestMethod("Dado um retConsSitNF3e com protNF3e e procEventoNF3e, quando desserializado, então lê o protocolo e o evento")]
    public void DadoRetConsSitComEventoQuandoDesserializadoEntaoLeProtocoloEEvento()
    {
        // Arrange
        var xml = RetConsSitComEvento();

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetConsSitNF3e>(xml);

        // Assert
        Assert.AreEqual(101, ret.cStat);
        Assert.AreEqual(Estado.RS, ret.cUF);
        Assert.AreEqual(RetornosSefazTeste.NumeroProtocolo, ret.protNF3e.infProt.nProt);
        Assert.AreEqual(1, ret.procEventoNF3e.Count);
        var proc = ret.procEventoNF3e[0];
        Assert.AreEqual("ID110111" + EventoDadosTeste.Chave + "001", proc.eventoNF3e.infEvento.Id);
        Assert.AreEqual(TipoEventoNF3e.Cancelamento, proc.eventoNF3e.infEvento.TipoEvento);
        Assert.IsInstanceOfType(proc.eventoNF3e.infEvento.detEvento.Evento, typeof(EvCancNF3e));
        Assert.AreEqual(EventoDadosTeste.JustificativaValida, ((EvCancNF3e)proc.eventoNF3e.infEvento.detEvento.Evento).xJust);
        Assert.IsNotNull(proc.eventoNF3e.Signature);
        Assert.AreEqual(135, proc.retEventoNF3e.infEvento.cStat);
        Assert.AreEqual("3312600000000002", proc.retEventoNF3e.infEvento.nProt);
    }

    [TestMethod("Dado um retConsSitNF3e com procEventoNF3e, quando serializado de novo, então o XML é idêntico e a assinatura do evento confere")]
    public void DadoRetConsSitComEventoQuandoSerializadoDeNovoEntaoIdentico()
    {
        // Arrange
        var xml = RetConsSitComEvento();

        // Act
        var novamente = FuncoesXml.ClasseParaXmlString(FuncoesXml.XmlStringParaClasse<RetConsSitNF3e>(xml));

        // Assert
        XmlTeste.AssertEquivalente(xml, novamente);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(novamente));
    }

    [TestMethod("Dado um retEventoNF3e registrado, quando desserializado e serializado de novo, então preserva os campos e o XSD aceita")]
    public void DadoRetEventoRegistradoQuandoIdaEVoltaEntaoPreservaCampos()
    {
        // Arrange
        var xml = RetornosSefazTeste.RetEventoNF3e(EventoDadosTeste.Chave);

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetEventoNF3e>(xml);
        var serializado = FuncoesXml.ClasseParaXmlString(ret);

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(serializado));
        var inf = ret.infEvento;
        Assert.AreEqual("43", inf.cOrgao);
        Assert.AreEqual(135, inf.cStat);
        Assert.AreEqual("110111", inf.tpEvento);
        Assert.AreEqual(TipoEventoNF3e.Cancelamento, inf.TipoEvento);
        Assert.AreEqual(1, inf.nSeqEvento);
        Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 11, 0, 0, TimeSpan.FromHours(-3)), inf.dhRegEvento);
    }

    [TestMethod("Dado um retEventoNF3e de rejeição sem os campos opcionais, quando serializado de novo, então os opcionais são omitidos")]
    public void DadoRetEventoRejeitadoQuandoSerializadoEntaoOmiteOpcionais()
    {
        // Arrange
        var xml = RetornosSefazTeste.RetEventoNF3e(EventoDadosTeste.Chave, 501);

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetEventoNF3e>(xml);
        var serializado = FuncoesXml.ClasseParaXmlString(ret);

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
        Assert.IsNull(ret.infEvento.nSeqEvento);
        Assert.IsNull(ret.infEvento.dhRegEvento);
        Assert.IsFalse(serializado.Contains("nSeqEvento"));
        Assert.IsFalse(serializado.Contains("dhRegEvento"));
    }

    [TestMethod("Dado um retEventoNF3e com tpEvento 999999 e cOrgao 92, quando desserializado, então não lança e TipoEvento é nulo")]
    public void DadoRetEventoComCodigosDesconhecidosQuandoDesserializadoEntaoTipoEventoNulo()
    {
        // Arrange
        var xml = RetornosSefazTeste.RetEventoNF3e(EventoDadosTeste.Chave, 135, "999999", "92");

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetEventoNF3e>(xml);

        // Assert
        Assert.AreEqual("999999", ret.infEvento.tpEvento);
        Assert.IsNull(ret.infEvento.TipoEvento);
        Assert.AreEqual("92", ret.infEvento.cOrgao);
        XmlTeste.AssertEquivalente(xml, FuncoesXml.ClasseParaXmlString(ret));
    }

    [TestMethod("Dado um eventoNF3e com tpEvento 999999 e detalhe sem classe, quando desserializado, então guarda o código e o XML do detalhe")]
    public void DadoEventoComTipoDesconhecidoQuandoDesserializadoEntaoGuardaCodigoEDetalhe()
    {
        // Arrange
        var xml = EventoDadosTeste.Cancelamento().ObterXmlString()
            .Replace("<cOrgao>43</cOrgao>", "<cOrgao>92</cOrgao>")
            .Replace("<tpEvento>110111</tpEvento>", "<tpEvento>999999</tpEvento>")
            .Replace("<evCancNF3e>", "<evMarcacaoFisco>").Replace("</evCancNF3e>", "</evMarcacaoFisco>");

        // Act
        var evento = FuncoesXml.XmlStringParaClasse<EventoNF3e>(xml);

        // Assert
        Assert.AreEqual("999999", evento.infEvento.tpEvento);
        Assert.IsNull(evento.infEvento.TipoEvento);
        Assert.AreEqual("92", evento.infEvento.cOrgao);
        Assert.IsNull(evento.infEvento.detEvento.Evento);
        Assert.IsNotNull(evento.infEvento.detEvento.EventoNaoMapeado);
        Assert.AreEqual("evMarcacaoFisco", evento.infEvento.detEvento.EventoNaoMapeado.LocalName);
        XmlTeste.AssertEquivalente(xml, FuncoesXml.ClasseParaXmlString(evento));
    }

    [TestMethod("Dado o TipoEvento tipado, quando atribuído e lido, então converte para o código de 6 dígitos e volta")]
    [DataRow(TipoEventoNF3e.Cancelamento, "110111")]
    [DataRow(TipoEventoNF3e.VinculacaoPagamento, "110300")]
    [DataRow(TipoEventoNF3e.LiberacaoPrazoCancelamento, "240170")]
    [DataRow(TipoEventoNF3e.CancelamentoVinculacaoPagamento, "110301")]
    [DataRow(TipoEventoNF3e.AutorizadoSubstituicao, "240140")]
    public void DadoTipoEventoQuandoAtribuidoEntaoConverteCodigo(TipoEventoNF3e tipo, string codigo)
    {
        // Arrange
        var inf = new InfEventoNF3e();

        // Act
        inf.TipoEvento = tipo;

        // Assert
        Assert.AreEqual(codigo, inf.tpEvento);
        Assert.AreEqual(tipo, inf.TipoEvento);
        Assert.AreEqual(tipo, TipoEventoNF3eConversao.DeCodigo(codigo));
    }

    [TestMethod("Dados códigos vazios ou não numéricos, quando convertidos em TipoEvento, então devolve nulo")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("ABCDEF")]
    [DataRow("-110111")]
    public void DadosCodigosInvalidosQuandoConvertidosEntaoNulo(string? codigo)
    {
        // Arrange / Act
        var tipo = TipoEventoNF3eConversao.DeCodigo(codigo!);

        // Assert
        Assert.IsNull(tipo);
    }

    [TestMethod("Dado o retorno real de status de MG, quando serializado de novo, então é idêntico, inclusive dhRetorno")]
    public void DadoStatusRealDeMgQuandoSerializadoDeNovoEntaoIdentico()
    {
        // Arrange
        var xml = RetornosSefazTeste.StatusServicoMg;

        // Act
        var serializado = FuncoesXml.ClasseParaXmlString(FuncoesXml.XmlStringParaClasse<RetConsStatServNF3e>(xml));

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
    }

    [TestMethod("Dado o retorno real de status da SVRS, quando serializado de novo, então é idêntico e omite dhRetorno")]
    public void DadoStatusRealDaSvrsQuandoSerializadoDeNovoEntaoIdentico()
    {
        // Arrange
        var xml = RetornosSefazTeste.StatusServicoSvrs;

        // Act
        var serializado = FuncoesXml.ClasseParaXmlString(FuncoesXml.XmlStringParaClasse<RetConsStatServNF3e>(xml));

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
    }
    [TestMethod("Dado o retConsSitNF3e com evento no formato da classe, quando validado no XSD, então o XSD recusa porque o procEventoNF3e admite um único elemento (xs:any)")]
    public void DadoRetConsSitComEventoQuandoValidadoNoXsdEntaoRecusaPorXsAnyUnico()
    {
        // Arrange
        // O XSD oficial (consSitNF3eTiposBasico_v1.00.xsd) define retConsSitNF3e/procEventoNF3e com um único
        // xs:any ("Retornar procEventoNF3e da versão correspondente"). A classe tipa o conteúdo como
        // eventoNF3e + retEventoNF3e (padrão da NF-e); o teste registra a divergência até haver um retorno real.
        var xml = RetConsSitComEvento();

        // Act
        var erros = SchemasTeste.Validador.Validar(xml);

        // Assert
        Assert.IsTrue(erros.Any(e => e.Contains("procEventoNF3e") && e.Contains("retEventoNF3e")), string.Join(" | ", erros));
    }
}
