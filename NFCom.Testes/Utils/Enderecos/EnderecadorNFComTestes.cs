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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFCom.Utils.Enderecos;

namespace NFCom.Testes.Utils.Enderecos;

/// <summary>
/// Testes de <see cref="EnderecadorNFCom"/>: autorizador por UF (MG, MS e MT próprios; as demais na SVRS) e URLs
/// dos webservices e do QR Code publicadas no Portal da NFCom.
/// </summary>
[TestClass]
public class EnderecadorNFComTestes
{
    [TestMethod("Dadas as UFs com autorizador próprio, quando obtido o autorizador, então devolve MG, MS ou MT")]
    [DataRow(Estado.MG, AutorizadorNFCom.MG)]
    [DataRow(Estado.MS, AutorizadorNFCom.MS)]
    [DataRow(Estado.MT, AutorizadorNFCom.MT)]
    [DataRow(Estado.RS, AutorizadorNFCom.SVRS)]
    public void DadasUfsComAutorizadorProprioQuandoObtidoEntaoDevolveAutorizador(Estado uf, AutorizadorNFCom esperado)
    {
        // Arrange / Act
        var autorizador = EnderecadorNFCom.ObterAutorizador(uf);

        // Assert
        Assert.AreEqual(esperado, autorizador);
    }

    [TestMethod("Dada qualquer outra UF, quando obtido o autorizador, então devolve a SVRS")]
    public void DadaQualquerOutraUfQuandoObtidoEntaoDevolveSvrs()
    {
        // Arrange
        var proprias = new[] { Estado.MG, Estado.MS, Estado.MT };
        var outras = Enum.GetValues(typeof(Estado)).Cast<Estado>().Where(uf => !proprias.Contains(uf)).ToList();

        // Act
        var naoSvrs = outras.Where(uf => EnderecadorNFCom.ObterAutorizador(uf) != AutorizadorNFCom.SVRS).ToList();

        // Assert
        Assert.IsTrue(outras.Count >= 24);
        Assert.AreEqual(0, naoSvrs.Count, "UFs fora da SVRS: " + string.Join(", ", naoSvrs));
    }

    [TestMethod("Dado um autorizador e um ambiente, quando obtidas as URLs, então devolve os endereços do Portal da NFCom")]
    [DataRow(AutorizadorNFCom.MG, TipoAmbiente.Producao, "https://nfcom.fazenda.mg.gov.br/nfcom/services/{0}", "https://portalnfcom.fazenda.mg.gov.br/qrcode")]
    [DataRow(AutorizadorNFCom.MG, TipoAmbiente.Homologacao, "https://hnfcom.fazenda.mg.gov.br/nfcom/services/{0}", "https://portalnfcom.fazenda.mg.gov.br/qrcode")]
    [DataRow(AutorizadorNFCom.MS, TipoAmbiente.Producao, "https://nfcom.sefaz.ms.gov.br/ws/{0}", "https://www.dfe.ms.gov.br/nfcom/qrcode")]
    [DataRow(AutorizadorNFCom.MS, TipoAmbiente.Homologacao, "https://hom.nfcom.sefaz.ms.gov.br/ws/{0}", "https://www.dfe.ms.gov.br/nfcom/qrcode")]
    [DataRow(AutorizadorNFCom.MT, TipoAmbiente.Producao, "https://www.sefaz.mt.gov.br/nfcom/services/{0}", "https://www.sefaz.mt.gov.br/nfcom-ext-fe/qrcode")]
    [DataRow(AutorizadorNFCom.MT, TipoAmbiente.Homologacao, "https://homologacao.sefaz.mt.gov.br/nfcom/services/{0}", "https://homologacao.sefaz.mt.gov.br/nfcom-ext-fe/qrcode")]
    [DataRow(AutorizadorNFCom.SVRS, TipoAmbiente.Producao, "https://nfcom.svrs.rs.gov.br/WS/{0}/{0}.asmx", "https://dfe-portal.svrs.rs.gov.br/nfcom/qrCode")]
    [DataRow(AutorizadorNFCom.SVRS, TipoAmbiente.Homologacao, "https://nfcom-homologacao.svrs.rs.gov.br/WS/{0}/{0}.asmx", "https://dfe-portal.svrs.rs.gov.br/nfcom/qrCode")]
    public void DadoAutorizadorEAmbienteQuandoObtidasUrlsEntaoDevolveEnderecosDoPortal(AutorizadorNFCom autorizador, TipoAmbiente ambiente, string modelo, string qrCode)
    {
        // Arrange / Act
        var urls = EnderecadorNFCom.ObterUrls(autorizador, ambiente);

        // Assert
        Assert.AreEqual(autorizador, urls.Autorizador);
        Assert.AreEqual(string.Format(modelo, "NFComRecepcao"), urls.NFComRecepcao);
        Assert.AreEqual(string.Format(modelo, "NFComConsulta"), urls.NFComConsulta);
        Assert.AreEqual(string.Format(modelo, "NFComStatusServico"), urls.NFComStatusServico);
        Assert.AreEqual(string.Format(modelo, "NFComRecepcaoEvento"), urls.NFComRecepcaoEvento);
        Assert.AreEqual(qrCode, urls.QrCode);
    }

    [TestMethod("Dada uma UF da SVRS, quando obtidas as URLs pela UF, então são as mesmas do autorizador SVRS")]
    [DataRow(Estado.SP)]
    [DataRow(Estado.RS)]
    [DataRow(Estado.PR)]
    public void DadaUfDaSvrsQuandoObtidasUrlsPelaUfEntaoIguaisAsDaSvrs(Estado uf)
    {
        // Arrange
        var esperado = EnderecadorNFCom.ObterUrls(AutorizadorNFCom.SVRS, TipoAmbiente.Producao);

        // Act
        var urls = EnderecadorNFCom.ObterUrls(uf, TipoAmbiente.Producao);

        // Assert
        Assert.AreEqual(AutorizadorNFCom.SVRS, urls.Autorizador);
        Assert.AreEqual(esperado.NFComRecepcao, urls.NFComRecepcao);
        Assert.AreEqual(esperado.QrCode, urls.QrCode);
    }

    [TestMethod("Dados os ambientes de produção e homologação, quando obtidas as URLs, então os hosts dos webservices diferem")]
    [DataRow(AutorizadorNFCom.MG)]
    [DataRow(AutorizadorNFCom.MS)]
    [DataRow(AutorizadorNFCom.MT)]
    [DataRow(AutorizadorNFCom.SVRS)]
    public void DadosAmbientesQuandoObtidasUrlsEntaoHostsDiferem(AutorizadorNFCom autorizador)
    {
        // Arrange / Act
        var producao = EnderecadorNFCom.ObterUrls(autorizador, TipoAmbiente.Producao);
        var homologacao = EnderecadorNFCom.ObterUrls(autorizador, TipoAmbiente.Homologacao);

        // Assert
        Assert.AreNotEqual(new Uri(producao.NFComRecepcao).Host, new Uri(homologacao.NFComRecepcao).Host);
        Assert.IsTrue(producao.NFComRecepcao.StartsWith("https://", StringComparison.Ordinal));
        Assert.IsTrue(homologacao.NFComRecepcao.StartsWith("https://", StringComparison.Ordinal));
    }

    [TestMethod("Dado um autorizador desconhecido, quando obtidas as URLs, então lança ArgumentOutOfRangeException")]
    public void DadoAutorizadorDesconhecidoQuandoObtidasUrlsEntaoLancaExcecao()
    {
        // Arrange
        var autorizador = (AutorizadorNFCom)99;

        // Act / Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => EnderecadorNFCom.ObterUrls(autorizador, TipoAmbiente.Producao));
    }
}
