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
using NFAg.Classes.Flags;
using NFAg.Classes.Servicos.Autorizacao;
using NFAg.Classes.Servicos.Consulta;
using NFAg.Classes.Servicos.Evento;
using NFAg.Classes.Servicos.Status;
using NFAg.Testes.Comum;
using NFAg.Utils.Extensoes;
using NFAg.Utils.Xml;

namespace NFAg.Testes.Classes.Servicos;

/// <summary>
/// Testes de serialização de ida e volta das classes dos serviços da NFAg (retNFAg, retConsSitNFAg com
/// procEventoNFAg, retEventoNFAg, retConsStatServNFAg e eventoNFAg), inclusive códigos de evento e de órgão
/// fora das enumerações.
/// </summary>
[TestClass]
public class SerializacaoServicosTestes
{
    private static string RetConsSitComEvento()
    {
        var evento = EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var retEvento = RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave);
        var protNFAg = ComposicaoXmlNFAg.ExtrairElemento(RetornosSefazTeste.RetNFAg(EventoDadosTeste.Chave), "protNFAg");
        return "<retConsSitNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>RS20261215100000</verAplic><cStat>101</cStat>"
             + "<xMotivo>Cancelamento de NFAg homologado</xMotivo><cUF>43</cUF>" + protNFAg
             + "<procEventoNFAg versao=\"1.00\">" + evento + retEvento + "</procEventoNFAg></retConsSitNFAg>";
    }

    [TestMethod("Dada a rejeição 203, quando desserializada e serializada de novo, então os campos são preservados")]
    public void DadaRejeicaoQuandoIdaEVoltaEntaoPreservaCampos()
    {
        // Arrange
        var xml = RetornosSefazTeste.Rejeicao;

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetNFAg>(xml);
        var novamente = FuncoesXml.XmlStringParaClasse<RetNFAg>(FuncoesXml.ClasseParaXmlString(ret));

        // Assert
        foreach (var r in new[] { ret, novamente })
        {
            Assert.AreEqual("1.00", r.versao);
            Assert.AreEqual(TipoAmbiente.Homologacao, r.tpAmb);
            Assert.AreEqual(Estado.RS, r.cUF);
            Assert.AreEqual("RS20261215100000", r.verAplic);
            Assert.AreEqual(203, r.cStat);
            Assert.AreEqual("Rejeição: Emissor não habilitado para emissão da NFAg", r.xMotivo);
            Assert.AreEqual(RetornosSefazTeste.ChaveRejeicao, r.protNFAg.infProt.chNFAg);
            Assert.AreEqual("2FJZQCV9wYNPoBhgq/ud6AL6o20=", r.protNFAg.infProt.digVal);
            Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 9, 36, 31, TimeSpan.FromHours(-3)), r.protNFAg.infProt.dhRecbto);
            Assert.IsNull(r.protNFAg.infProt.nProt);
        }
    }

    [TestMethod("Dado um retNFAg serializado a partir da classe, quando validado, então atende ao XSD")]
    public void DadoRetNFAgSerializadoQuandoValidadoEntaoAtendeAoXsd()
    {
        // Arrange
        var ret = FuncoesXml.XmlStringParaClasse<RetNFAg>(RetornosSefazTeste.RetNFAg(EventoDadosTeste.Chave));

        // Act
        var xml = FuncoesXml.ClasseParaXmlString(ret);

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
    }

    [TestMethod("Dado um retConsSitNFAg com protNFAg e procEventoNFAg, quando desserializado, então lê o protocolo e o evento")]
    public void DadoRetConsSitComEventoQuandoDesserializadoEntaoLeProtocoloEEvento()
    {
        // Arrange
        var xml = RetConsSitComEvento();

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetConsSitNFAg>(xml);

        // Assert
        Assert.AreEqual(101, ret.cStat);
        Assert.AreEqual(Estado.RS, ret.cUF);
        Assert.AreEqual(RetornosSefazTeste.NumeroProtocolo, ret.protNFAg.infProt.nProt);
        Assert.AreEqual(1, ret.procEventoNFAg.Count);
        var proc = ret.procEventoNFAg[0];
        Assert.AreEqual("ID110111" + EventoDadosTeste.Chave + "001", proc.eventoNFAg.infEvento.Id);
        Assert.AreEqual(TipoEventoNFAg.Cancelamento, proc.eventoNFAg.infEvento.TipoEvento);
        Assert.IsInstanceOfType(proc.eventoNFAg.infEvento.detEvento.Evento, typeof(EvCancNFAg));
        Assert.AreEqual(EventoDadosTeste.JustificativaValida, ((EvCancNFAg)proc.eventoNFAg.infEvento.detEvento.Evento).xJust);
        Assert.IsNotNull(proc.eventoNFAg.Signature);
        Assert.AreEqual(135, proc.retEventoNFAg.infEvento.cStat);
        Assert.AreEqual("4432600000000002", proc.retEventoNFAg.infEvento.nProt);
    }

    [TestMethod("Dado um retConsSitNFAg com procEventoNFAg, quando serializado de novo, então o XML é idêntico e a assinatura do evento confere")]
    public void DadoRetConsSitComEventoQuandoSerializadoDeNovoEntaoIdentico()
    {
        // Arrange
        var xml = RetConsSitComEvento();

        // Act
        var novamente = FuncoesXml.ClasseParaXmlString(FuncoesXml.XmlStringParaClasse<RetConsSitNFAg>(xml));

        // Assert
        XmlTeste.AssertEquivalente(xml, novamente);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(novamente));
    }

    [TestMethod("Dado um retEventoNFAg registrado, quando desserializado e serializado de novo, então preserva os campos e o XSD aceita")]
    public void DadoRetEventoRegistradoQuandoIdaEVoltaEntaoPreservaCampos()
    {
        // Arrange
        var xml = RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave);

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetEventoNFAg>(xml);
        var serializado = FuncoesXml.ClasseParaXmlString(ret);

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(serializado));
        var inf = ret.infEvento;
        Assert.AreEqual("43", inf.cOrgao);
        Assert.AreEqual(135, inf.cStat);
        Assert.AreEqual("110111", inf.tpEvento);
        Assert.AreEqual(TipoEventoNFAg.Cancelamento, inf.TipoEvento);
        Assert.AreEqual(1, inf.nSeqEvento);
        Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 11, 0, 0, TimeSpan.FromHours(-3)), inf.dhRegEvento);
    }

    [TestMethod("Dado um retEventoNFAg de rejeição sem os campos opcionais, quando serializado de novo, então os opcionais são omitidos")]
    public void DadoRetEventoRejeitadoQuandoSerializadoEntaoOmiteOpcionais()
    {
        // Arrange
        var xml = RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave, 501);

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetEventoNFAg>(xml);
        var serializado = FuncoesXml.ClasseParaXmlString(ret);

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
        Assert.IsNull(ret.infEvento.nSeqEvento);
        Assert.IsNull(ret.infEvento.dhRegEvento);
        Assert.IsFalse(serializado.Contains("nSeqEvento"));
        Assert.IsFalse(serializado.Contains("dhRegEvento"));
    }

    [TestMethod("Dado um retEventoNFAg com tpEvento 999999 e cOrgao 92, quando desserializado, então não lança e TipoEvento é nulo")]
    public void DadoRetEventoComCodigosDesconhecidosQuandoDesserializadoEntaoTipoEventoNulo()
    {
        // Arrange
        var xml = RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave, 135, "999999", "92");

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetEventoNFAg>(xml);

        // Assert
        Assert.AreEqual("999999", ret.infEvento.tpEvento);
        Assert.IsNull(ret.infEvento.TipoEvento);
        Assert.AreEqual("92", ret.infEvento.cOrgao);
        XmlTeste.AssertEquivalente(xml, FuncoesXml.ClasseParaXmlString(ret));
    }

    [TestMethod("Dado um eventoNFAg com tpEvento 999999 e detalhe sem classe, quando desserializado, então guarda o código e o XML do detalhe")]
    public void DadoEventoComTipoDesconhecidoQuandoDesserializadoEntaoGuardaCodigoEDetalhe()
    {
        // Arrange
        var xml = EventoDadosTeste.Cancelamento().ObterXmlString()
            .Replace("<cOrgao>43</cOrgao>", "<cOrgao>92</cOrgao>")
            .Replace("<tpEvento>110111</tpEvento>", "<tpEvento>999999</tpEvento>")
            .Replace("<evCancNFAg>", "<evMarcacaoFisco>").Replace("</evCancNFAg>", "</evMarcacaoFisco>");

        // Act
        var evento = FuncoesXml.XmlStringParaClasse<EventoNFAg>(xml);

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
    [DataRow(TipoEventoNFAg.Cancelamento, "110111")]
    [DataRow(TipoEventoNFAg.VinculacaoPagamento, "110300")]
    [DataRow(TipoEventoNFAg.LiberacaoPrazoCancelamento, "240170")]
    [DataRow(TipoEventoNFAg.CancelamentoVinculacaoPagamento, "110301")]
    [DataRow(TipoEventoNFAg.AutorizadaSubstituicao, "240140")]
    public void DadoTipoEventoQuandoAtribuidoEntaoConverteCodigo(TipoEventoNFAg tipo, string codigo)
    {
        // Arrange
        var inf = new InfEventoNFAg();

        // Act
        inf.TipoEvento = tipo;

        // Assert
        Assert.AreEqual(codigo, inf.tpEvento);
        Assert.AreEqual(tipo, inf.TipoEvento);
        Assert.AreEqual(tipo, TipoEventoNFAgConversao.DeCodigo(codigo));
    }

    [TestMethod("Dados códigos vazios ou não numéricos, quando convertidos em TipoEvento, então devolve nulo")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("ABCDEF")]
    [DataRow("-110111")]
    public void DadosCodigosInvalidosQuandoConvertidosEntaoNulo(string? codigo)
    {
        // Arrange / Act
        var tipo = TipoEventoNFAgConversao.DeCodigo(codigo!);

        // Assert
        Assert.IsNull(tipo);
    }

    [TestMethod("Dado o retorno de status com dhRetorno, quando serializado de novo, então é idêntico, inclusive dhRetorno")]
    public void DadoStatusComDhRetornoQuandoSerializadoDeNovoEntaoIdentico()
    {
        // Arrange
        var xml = RetornosSefazTeste.StatusServicoComRetorno;

        // Act
        var serializado = FuncoesXml.ClasseParaXmlString(FuncoesXml.XmlStringParaClasse<RetConsStatServNFAg>(xml));

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
    }

    [TestMethod("Dado o retorno de status sem dhRetorno, quando serializado de novo, então é idêntico e omite dhRetorno")]
    public void DadoStatusSemDhRetornoQuandoSerializadoDeNovoEntaoIdentico()
    {
        // Arrange
        var xml = RetornosSefazTeste.StatusServico;

        // Act
        var serializado = FuncoesXml.ClasseParaXmlString(FuncoesXml.XmlStringParaClasse<RetConsStatServNFAg>(xml));

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
    }
    [TestMethod("Dado o retConsSitNFAg com evento no formato da classe, quando validado no XSD, então o XSD recusa porque o procEventoNFAg admite um único elemento (xs:any)")]
    public void DadoRetConsSitComEventoQuandoValidadoNoXsdEntaoRecusaPorXsAnyUnico()
    {
        // Arrange
        // O XSD oficial (consSitNFAgTiposBasico_v1.00.xsd) define retConsSitNFAg/procEventoNFAg com um único
        // xs:any ("Retornar procEventoNFAg da versão correspondente"). A classe tipa o conteúdo como
        // eventoNFAg + retEventoNFAg (padrão da NF-e); o teste registra a divergência até haver um retorno real.
        var xml = RetConsSitComEvento();

        // Act
        var erros = SchemasTeste.Validador.Validar(xml);

        // Assert
        Assert.IsTrue(erros.Any(e => e.Contains("procEventoNFAg") && e.Contains("retEventoNFAg")), string.Join(" | ", erros));
    }
}
