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

namespace NFCom.Classes.Informacoes
{
    /// <summary>#257 - gRespTec - Tipo Dados do Responsável Técnico pela emissão do DF-e (TRespTec).</summary>
    [Serializable]
    public class RespTec
    {
        /// <summary>#258 - CNPJ - CNPJ da pessoa jurídica responsável técnica pelo sistema utilizado na emissão do documento fiscal eletrônico</summary>
        [XmlElement("CNPJ")]
        public string CNPJ { get; set; }

        /// <summary>#259 - xContato - Nome da pessoa a ser contatada (2-60)</summary>
        [XmlElement("xContato")]
        public string xContato { get; set; }

        /// <summary>#260 - email - E-mail da pessoa jurídica a ser contatada</summary>
        [XmlElement("email")]
        public string email { get; set; }

        /// <summary>#261 - fone - Telefone da pessoa jurídica a ser contatada (DDD + número; 7-12 dígitos)</summary>
        [XmlElement("fone")]
        public string fone { get; set; }

        /// <summary>#263 - idCSRT - Identificador do código de segurança do responsável técnico (3 dígitos; sequência XML opcional #262 com hashCSRT)</summary>
        [XmlElement("idCSRT")]
        public string idCSRT { get; set; }

        /// <summary>#264 - hashCSRT - Hash do token do código de segurança do responsável técnico: SHA-1 + base64 do CSRT + chave de acesso (base64Binary de 20 bytes / 28 caracteres; obrigatório junto com idCSRT)</summary>
        [XmlElement("hashCSRT")]
        public string hashCSRT { get; set; }
    }
}
