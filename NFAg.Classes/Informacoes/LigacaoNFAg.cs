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
using System.Xml.Serialization;
using NFAg.Classes.Flags;

namespace NFAg.Classes.Informacoes
{
    /// <summary>#63 - ligacao - Dados da ligação (MOC Anexo I 1.00l, §3).</summary>
    [Serializable]
    public class LigacaoNFAg
    {
        /// <summary>#64 - idLigacao - Código único de identificação da ligação (1-20)</summary>
        [XmlElement("idLigacao")]
        public string idLigacao { get; set; }

        /// <summary>#65 - idCodCliente - Código de identificação do cliente na empresa emitente (2-20; opcional)</summary>
        [XmlElement("idCodCliente")]
        public string idCodCliente { get; set; }

        /// <summary>#66 - tpLigacao - Tipo de ligação: 1 - Água; 2 - Esgoto; 3 - Água e esgoto</summary>
        [XmlElement("tpLigacao")]
        public TipoLigacaoNFAg tpLigacao { get; set; }

        /// <summary>#68 - latGPS - Latitude do ponto geográfico da ligação (TLatitude, 6 casas decimais; informada como texto para preservar o formato)</summary>
        [XmlElement("latGPS")]
        public string latGPS { get; set; }

        /// <summary>#69 - longGPS - Longitude do ponto geográfico da ligação (TLongitude, 6 casas decimais; informada como texto para preservar o formato)</summary>
        [XmlElement("longGPS")]
        public string longGPS { get; set; }

        /// <summary>#70 - codRoteiroLeitura - Roteiro da leitura para uso operacional (2-100; opcional)</summary>
        [XmlElement("codRoteiroLeitura")]
        public string codRoteiroLeitura { get; set; }
    }
}
