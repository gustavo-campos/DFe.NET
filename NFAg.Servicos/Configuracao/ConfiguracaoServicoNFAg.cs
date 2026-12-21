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
using System.Security.Cryptography.X509Certificates;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using NFAg.Utils.Enderecos;

namespace NFAg.Servicos.Configuracao
{
    /// <summary>
    /// Configuração dos serviços da NFAg.
    /// </summary>
    public class ConfiguracaoServicoNFAg
    {
        /// <summary>UF do emitente; usada no status do serviço; o autorizador é sempre a SVRS (MOC Visão Geral §3.8).</summary>
        public Estado cUF { get; set; }

        /// <summary>Ambiente usado na consulta de status e na consulta de situação.</summary>
        public TipoAmbiente tpAmb { get; set; } = TipoAmbiente.Homologacao;

        /// <summary>Certificado digital do emitente (com chave privada). Usado na conexão TLS mútua e na assinatura.</summary>
        public X509Certificate2 Certificado { get; set; }

        /// <summary>Tempo limite das chamadas aos webservices, em milissegundos.</summary>
        public int TimeOut { get; set; } = 30000;

        /// <summary>Indica se as mensagens são validadas contra os schemas XSD antes do envio. Padrão: sim.</summary>
        public bool ValidarSchemas { get; set; } = true;

        /// <summary>Pasta com outro pacote de schemas; <c>null</c> usa os schemas embutidos em NFAg.Utils.</summary>
        public string DiretorioSchemas { get; set; }

        /// <summary>
        /// Endereços próprios dos webservices. Quando <c>null</c>, usa <see cref="EnderecadorNFAg"/> com a UF e o ambiente.
        /// </summary>
        public UrlNFAg Urls { get; set; }

        /// <summary>Versão do leiaute (atributo versao das mensagens). Padrão "1.00".</summary>
        public string VersaoLeiaute { get; set; } = "1.00";

        /// <summary>
        /// Devolve os endereços para a UF e o ambiente informados, respeitando <see cref="Urls"/> quando preenchido.
        /// </summary>
        /// <param name="uf">UF do emitente.</param>
        /// <param name="ambiente">Ambiente.</param>
        /// <returns>Os endereços dos webservices.</returns>
        public UrlNFAg ObterUrls(Estado uf, TipoAmbiente ambiente)
        {
            return Urls ?? EnderecadorNFAg.ObterUrls(uf, ambiente);
        }
    }
}
