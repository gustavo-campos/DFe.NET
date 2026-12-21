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

namespace NFAg.Classes.Informacoes
{
    /// <summary>#74 - gMed - Grupo de informações do medidor (MOC Anexo I 1.00l, §3).</summary>
    [Serializable]
    public class GMedNFAg
    {
        /// <summary>#75 - nMed - Número de referência do medidor, relacionado nos itens em gMedicao/nMed (01 a 99)</summary>
        [XmlAttribute("nMed")]
        public string nMed { get; set; }

        /// <summary>#76 - idMedidor - Identificação do medidor (2-20; sem medidor, informar "000000")</summary>
        [XmlElement("idMedidor")]
        public string idMedidor { get; set; }

        /// <summary>#77 - dMedAnt - Data da leitura anterior (AAAA-MM-DD; na 1ª leitura, a data de instalação do hidrômetro)</summary>
        [XmlIgnore]
        public DateTime dMedAnt { get; set; }

        /// <summary>Proxy de serialização de <see cref="dMedAnt"/>.</summary>
        [XmlElement("dMedAnt")]
        public string ProxydMedAnt
        {
            get { return dMedAnt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            set { dMedAnt = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }

        /// <summary>#78 - dMedAtu - Data da leitura atual (AAAA-MM-DD)</summary>
        [XmlIgnore]
        public DateTime dMedAtu { get; set; }

        /// <summary>Proxy de serialização de <see cref="dMedAtu"/>.</summary>
        [XmlElement("dMedAtu")]
        public string ProxydMedAtu
        {
            get { return dMedAtu.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
            set { dMedAtu = DateTime.ParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture); }
        }
    }
}
