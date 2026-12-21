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
using CTe.CTeOSDocumento.Common;

namespace NFAg.Wsdl.Servicos
{
    /// <summary>
    /// Webservice de consulta do status do serviço da NFAg (MOC Visão Geral 1.00l, §4.4 "Serviço de Consulta Status do Serviço de Autorização"). Recebe <c>consStatServNFAg</c> e devolve <c>retConsStatServNFAg</c>.
    /// </summary>
    /// <remarks>WSDL da SVRS, único autorizador (ver <c>ContratoSoapNFAg</c> e <c>EnderecadorNFAg</c>): <c>http://www.portalfiscal.inf.br/nfag/wsdl/NFAgStatusServico</c>; soapAction: <c>http://www.portalfiscal.inf.br/nfag/wsdl/NFAgStatusServico/nfagStatusServicoNF</c>.</remarks>
    public sealed class NFAgStatusServico : NFAgServicoWsdlBase
    {
        /// <summary>
        /// Cria o cliente do webservice NFAgStatusServico.
        /// </summary>
        /// <param name="configuracao">Configuração do webservice (URL, certificado digital e timeout em milissegundos).</param>
        public NFAgStatusServico(WsdlConfiguracao configuracao) : base(configuracao)
        {
        }

        /// <summary>
        /// Cria o cliente do webservice NFAgStatusServico com o namespace e a soapAction do autorizador.
        /// </summary>
        /// <param name="configuracao">Configuração do webservice (URL, certificado digital e timeout em milissegundos).</param>
        /// <param name="nomeServico">Nome do serviço no namespace do WSDL do autorizador; <c>null</c> ou vazio usa o padrão da SVRS.</param>
        /// <param name="nomeOperacao">Nome da operação na soapAction do autorizador; <c>null</c> ou vazio usa o padrão da SVRS.</param>
        public NFAgStatusServico(WsdlConfiguracao configuracao, string nomeServico, string nomeOperacao) : base(configuracao, nomeServico, nomeOperacao)
        {
        }

        /// <inheritdoc />
        protected override string NomeServicoPadrao { get { return "NFAgStatusServico"; } }

        /// <inheritdoc />
        protected override string NomeOperacaoPadrao { get { return "nfagStatusServicoNF"; } }

        /// <inheritdoc />
        public override bool CompactarMensagem { get { return false; } }
    }
}
