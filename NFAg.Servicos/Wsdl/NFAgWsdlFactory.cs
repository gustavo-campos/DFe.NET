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
using NFAg.Classes.Servicos;
using NFAg.Wsdl.Servicos;

namespace NFAg.Servicos.Wsdl
{
    /// <summary>
    /// Cria os clientes SOAP da NFAg. Pode ser substituída nos testes para simular a SEFAZ.
    /// </summary>
    public interface INFAgWsdlFactory
    {
        /// <summary>Cria o cliente de um webservice da NFAg.</summary>
        /// <param name="servico">Serviço.</param>
        /// <param name="configuracao">URL, certificado e timeout.</param>
        /// <param name="contrato">Namespace e soapAction do WSDL do autorizador (<see cref="NFAg.Utils.Enderecos.UrlNFAg"/>); <c>null</c> usa o padrão da SVRS.</param>
        /// <returns>O cliente SOAP.</returns>
        INFAgServicoWsdl Criar(ServicoNFAg servico, WsdlConfiguracao configuracao, ContratoSoapNFAg contrato = null);
    }

    /// <summary>Webservices da NFAg.</summary>
    public enum ServicoNFAg
    {
        /// <summary>NFAgRecepcao (recepção síncrona).</summary>
        Recepcao,

        /// <summary>NFAgConsulta (consulta da situação).</summary>
        Consulta,

        /// <summary>NFAgStatusServico (status do serviço).</summary>
        StatusServico,

        /// <summary>NFAgRecepcaoEvento (recepção de eventos).</summary>
        RecepcaoEvento
    }

    /// <summary>
    /// Implementação padrão: cria os clientes SOAP reais de <see cref="NFAg.Wsdl.Servicos"/>.
    /// </summary>
    public class NFAgWsdlFactory : INFAgWsdlFactory
    {
        /// <inheritdoc />
        public INFAgServicoWsdl Criar(ServicoNFAg servico, WsdlConfiguracao configuracao, ContratoSoapNFAg contrato = null)
        {
            var nomeServico = contrato != null ? contrato.NomeServico : null;
            var nomeOperacao = contrato != null ? contrato.NomeOperacao : null;
            switch (servico)
            {
                case ServicoNFAg.Recepcao: return new NFAgRecepcao(configuracao, nomeServico, nomeOperacao);
                case ServicoNFAg.Consulta: return new NFAgConsulta(configuracao, nomeServico, nomeOperacao);
                case ServicoNFAg.StatusServico: return new NFAgStatusServico(configuracao, nomeServico, nomeOperacao);
                default: return new NFAgRecepcaoEvento(configuracao, nomeServico, nomeOperacao);
            }
        }
    }
}
