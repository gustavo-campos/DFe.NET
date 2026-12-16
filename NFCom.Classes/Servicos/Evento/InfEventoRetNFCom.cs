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
using System.Globalization;
using System.Xml.Serialization;
using DFe.Classes.Flags;
using NFCom.Classes.Flags;

namespace NFCom.Classes.Servicos.Evento
{
    /// <summary>
    /// FR03 - infEvento - Grupo de informações do registro do Evento de <see cref="RetEventoNFCom"/>.
    /// <para>Os campos chNFCom a nProt são preenchidos na homologação do evento (cStat 134, 135 ou 136); dhRegEvento e nProt não
    /// são preenchidos em caso de erro.</para>
    /// </summary>
    [Serializable]
    public class InfEventoRetNFCom
    {
        /// <summary>FR04 - Id - Identificador da TAG a ser assinada, informado somente se o órgão de registro assinar a resposta ("ID" + nProt; pattern <c>ID[0-9]{16}</c>). Opcional.</summary>
        [XmlAttribute("Id")]
        public string Id { get; set; }

        /// <summary>FR05 - tpAmb - Identificação do Ambiente: 1 - Produção / 2 - Homologação.</summary>
        [XmlElement("tpAmb")]
        public TipoAmbiente tpAmb { get; set; }

        /// <summary>FR06 - verAplic - Versão da aplicação que registrou o Evento (TVerAplic, 1-20).</summary>
        [XmlElement("verAplic")]
        public string verAplic { get; set; }

        /// <summary>
        /// FR07 - cOrgao - Código do órgão que registrou o Evento (TCOrgaoIBGE, 2 dígitos).
        /// <para>Mantido como texto porque o XSD aceita também 90, 91, 92 e 93.</para>
        /// </summary>
        [XmlElement("cOrgao")]
        public string cOrgao { get; set; }

        /// <summary>FR08 - cStat - Código do status da resposta (TStat).</summary>
        [XmlElement("cStat")]
        public int cStat { get; set; }

        /// <summary>FR09 - xMotivo - Descrição do status da resposta (TMotivo, 1-255).</summary>
        [XmlElement("xMotivo")]
        public string xMotivo { get; set; }

        /// <summary>FR10 - chNFCom - Chave de Acesso da NFCom vinculada ao evento (TChDFe, 44). Opcional.</summary>
        [XmlElement("chNFCom")]
        public string chNFCom { get; set; }

        /// <summary>FR11 - tpEvento - Código do Tipo do Evento (ver <see cref="TipoEventoNFCom"/>). Opcional.</summary>
        /// <remarks>Mantido como texto para que códigos de evento novos sejam lidos sem erro. Use <see cref="TipoEvento"/> para o valor tipado.</remarks>
        [XmlElement("tpEvento")]
        public string tpEvento { get; set; }

        /// <summary>Valor tipado de <see cref="tpEvento"/>; <c>null</c> quando ausente ou fora de <see cref="TipoEventoNFCom"/>.</summary>
        [XmlIgnore]
        public TipoEventoNFCom? TipoEvento
        {
            get { return TipoEventoNFComConversao.DeCodigo(tpEvento); }
        }

        /// <summary>FR12 - xEvento - Descrição do Evento (4-60 no XSD; o MOC indica 5-60). Opcional.</summary>
        [XmlElement("xEvento")]
        public string xEvento { get; set; }

        /// <summary>FR13 - nSeqEvento - Sequencial do evento para o mesmo tipo de evento (1-3 dígitos). Opcional.</summary>
        [XmlElement("nSeqEvento")]
        public int? nSeqEvento { get; set; }

        /// <summary>Controla a serialização de <see cref="nSeqEvento"/> (omitido quando nulo).</summary>
        [XmlIgnore]
        public bool nSeqEventoSpecified { get { return nSeqEvento.HasValue; } }

        /// <summary>FR14 - dhRegEvento - Data e hora do recebimento ou do registro do evento (TDateTimeUTC). Opcional.</summary>
        [XmlIgnore]
        public DateTimeOffset? dhRegEvento { get; set; }

        /// <summary>Proxy de serialização de <see cref="dhRegEvento"/>.</summary>
        [XmlElement("dhRegEvento")]
        public string ProxydhRegEvento
        {
            get { return dhRegEvento.HasValue ? dhRegEvento.Value.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture) : null; }
            set { dhRegEvento = string.IsNullOrWhiteSpace(value) ? (DateTimeOffset?)null : DateTimeOffset.Parse(value, CultureInfo.InvariantCulture); }
        }

        /// <summary>FR15 - nProt - Número do protocolo de registro do evento (TProt, 16). Opcional.</summary>
        [XmlElement("nProt")]
        public string nProt { get; set; }
    }
}
