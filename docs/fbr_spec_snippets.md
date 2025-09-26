# Extracted snippets from Technical-Documentation-for-DI-API-V1.12.pdf

## p.2 — status

Document Version :1.12 PRAL © 2025 – All rights reserved Page 2 of 51    Document Information        Technical Specification for DI API  Document Name   Digital Invoicing (DI)  Project Name   1.12  Version   Issued  Status   Muhammad Umair Siddique  Author   Mehboob Ur Rehman, Sohail Anjum  First Reviewer(s)    7-Apr-2025  First Review Date    SA&D Wing  Approver    7-Apr-2025  Issue Date    Muhammad Umair Siddique  Updated by    24-July-2025  Last Update Date    Arslan Nazir  Update Reviewed by    SD Wing  Distribution    External  Category    Public  Privacy Level

---

## p.3 — SRO

Json & Error Codes Updated  4.  01-Jun-25 Naseem Ahmed Razzaq  Sample Jason for Sandbox & Production  Updated  ST ATL API production (Added)  5.  03-Jun-25 Arslan Nazir  Updates:   Sales Error Codes   Purchase Error Codes   Scenarios for Sandbox Testing   Applicable Scenarios based on  Business Activity  6.  10-Jun-25 Adeel Abbasi Fields description updated  7.  18-Jun-25 Naseem Ahmed Razzaq SRO URL updated  8.  24-Jun-25 Naseem Ahmed Razzaq Sample JSON updated  9.  25-Jun-25 Adeel Abbasi Fields description updated  10.  30-Jun-25 Arslan Nazir Minor Change in applicable Scenarios  11.  02-July-25 Mehboob Ur Rehman Sample JSON updated  12.  24-July-25 Arslan Nazir   Description of SN010, SN018 and  SN019 Updated   Error Codes 401 & 402 added

---

## p.4 — QR

or Digital Invoicing – SRO Item ID .................................................................... 32  5.11 Web method for Digital Invoicing – STATL ................................................................................. 33  5.12 Web method for Digital Invoicing – STATL ................................................................................. 34  6. Digital Invoicing Logo & QR Code Printing .......................................................................................... 35  7. Sales Error Codes ................................................................................................................................ 36  8. Purchase Error Codes .......................................................................................................................... 42  9. Scenarios for Sandbox Testing ............................................................................................................ 46  10. Applicable Scenarios based on Business Activity ............................................................................ 47

---

## p.6 — token

real-time using Web API shared by FBR. The Data  Format of this service will be as per object models referred below in this document.  3.  Web API   This Web API resides on PRAL ESP (Enterprise Service Platform) and is exposed with  methods to facilitate Digital Invoicing sharing between Supply Chain Operators and FBR.    3.1. Web API Security  This Web API is secured and will require a security token to be passed in the header of  each request. This security token will be issued by PRAL and given to Supply Chain  Operators along with all URLs to access the web API. This security token will have a validity  of 5 Years, and a new token will be requested by the Supply Chain Operators upon expiry,  and a new security token will automatically be issued to access these services.    Figure 1 below illustrates how to pass this token in the header of each request using  Postman.      Figure 2 Security Key added with the word "Bearer" will be passed on in Value of parameter  Authorization  3.2. Web Methods Details  Web APIs expose different web methods for data sharing. The details of these web  methods are as follows.    Digital Invoicing API   Digital Invoicing Reference APIs

---

## p.7 — postinvoicedata

25 – All rights reserved Page 7 of 51    4. Digital Invoicing API   Web method for Digital Invoicing - Post   Web method for Digital Invoicing - Validate  Note: DI data acquisition API URL's are mentioned in this document will remain the same for  Sandbox and Production routing will be based on the security token being used.    4.1. Web method for Digital Invoicing - Post  The first web method (postinvoicedata) will be used on a real time basis. The API  consumer will have to send object model mentioned below. This method will take  following parameters and will return JSON response as shown in example below.     4.1.1. Sample JSON Data (For Sandbox Only):  Input Parameters of the first web method (postinvoicedata) will be as follows:  Note: Invoice Header will only be added once in the object model.  Sandbox URL: https://gw.fbr.gov.pk/di_data/v1/di/postinvoicedata_sb    {      "invoiceType": "Sale Invoice",        "invoiceDate": "2025-04-21",        "sellerNTNCNIC": "….7 or 13 digit of seller NTN/CNIC….",      "sellerBusinessName": "Company 8",        "sellerProvince": "Sindh",        "sellerAddress": "Karachi",        "buyerNTNCNIC": "….7 or 13 digit of buyer NTN/CNIC….",

---

## p.8 — UOM

Document Version :1.12 PRAL © 2025 – All rights reserved Page 8 of 51                  "hsCode": "0101.2100",                "productDescription": "product Description",                "rate": "18%",                "uoM": "Numbers, pieces, units",                "quantity": 1.0000,                "totalValues": 0.00,                "valueSalesExcludingST":1000.00,                "fixedNotifiedValueOrRetailPrice":0.00,                "salesTaxApplicable": 180.00,                "salesTaxWithheldAtSource":0.00,                "extraTax": 0.00,                "furtherTax": 120.00,                "sroScheduleNo": "",                "fedPayable": 0.00,                "discount": 0.00,                "saleType": "Goods at standard rate (default)",                "sroItemSerialNo": ""            }        ]    }

---

## p.9 — postinvoicedata

Document Version :1.12 PRAL © 2025 – All rights reserved Page 9 of 51    4.1.2. Sample JSON Data (For Production):  Input Parameters of the first web method (postinvoicedata) will be as follows:  Note: Invoice Header will only be added once in the object model.  Production URL: https://gw.fbr.gov.pk/di_data/v1/di/postinvoicedata   {      "invoiceType": "Sale Invoice",      "invoiceDate": "2025-04-21",      "sellerNTNCNIC": "….7 or 13 digit of seller NTN/CNIC….",      "sellerBusinessName": "Company 8",      "sellerProvince": "Sindh",      "sellerAddress": "Karachi",      "buyerNTNCNIC": "….7 or 13 digit of buyer NTN/CNIC….",      "buyerBusinessName": "FERTILIZER MANUFAC IRS NEW",      "buyerProvince": "Sindh",      "buyerAddress": "Karachi",      "buyerRegistrationType": "Unregistered",      "invoiceRefNo": "",          "items": [          {              "hsCode": "0101.2100",              "productDescription": "product Description",

---

## p.10 — SRO

Document Version :1.12 PRAL © 2025 – All rights reserved Page 10 of 51                "furtherTax": 120.00,              "sroScheduleNo": "SRO123",              "fedPayable": 0.00,              "discount": 0.00,              "saleType": "Goods at standard rate (default)",              "sroItemSerialNo": ""          }      ]  }  Invoice Field Description     JSON Field Json Data  Type Required Sample Data Description  InvoiceType string Required "Sale Invoice" • Sales Invoice  • Debit Note  invoiceDate date Required "2025-04-21" Date of Invoice  Issuance  sellerNTNCNIC string Required "0786909" Seller NTN/CNIC  sellerBusinessName string Required "Company 8" Seller Business Name  sellerProvince string Required "Sindh"   Seller province  (province from  reference API 5.1)  sellerAddress string Required "Karachi" Seller business  Address  buyerNTNCNIC string  Required  (Optional in  case of  Unregistered)  100000

---

## p.11 — UOM

Refer to 9. Scenarios  for Sandbox Testing)    Invoice Items Field Description     JSON Field  Json  Data  Type  required sample data Description  hsCode String Required "0101.2100" Harmonized System (HS) Code  of the product.  productDescription String Required "product  Description"  Details of the product or  service sold.  rate String Required 18% Tax Rate (ratE_DESC from  reference API 5.8)  uoM String Required  "Numbers,  pieces,  units"  Unit of Measurement (uom  from reference API 5.6)  quantity Number  (Decimal) Required 1.0000 Quantity of the item sold  totalValues Number  (Decimal) Required 0.00 Total Sales Value (Including  Tax)  valueSalesExcludingST Number  (Decimal) Required 1000.00 Sales Value Excluding sales tax  fixedNotifiedValueOrRetailPrice Number  (Decimal) Required 0.00 Notified fixed price or retail  price,  (Item Based)  salesTaxApplicable Number  (Decimal) Required 180.00  Amount of Sales Tax/ FED in  sales tax mode  (Excluding Further & Extra tax)  salesTaxWithheldAtSource Number  (Decimal) Required 0.00 Sales Tax Withheld at source  extraTax Number  (Decimal) Optional 0.00 Any Extra Tax (if applicable)  furtherTax Number  (Decimal) Optional 120.00 Furthe

---

## p.12 — SRO

Document Version :1.12 PRAL © 2025 – All rights reserved Page 12 of 51    discount Number  (Decimal) Optional 70.00 Any Discount (if applicable)  saleType String Required  "Goods at  standard rate  (default)"  Type of Sale  sroItemSerialNo String Optional "" Item serial number in SRO    4.1.3. Sample JSON Valid Response:       {        "invoiceNumber": "7000007DI1747119701593",      "dated": "2025-05-13 12:01:41",      "validationResponse": {          "statusCode": "00",          "status": "Valid",          "error": "",          "invoiceStatuses": [              {                  "itemSNo": "1",                  "statusCode": "00",                  "status": "Valid",                  "invoiceNo": "7000007DI1747119701593-1",                  "errorCode": "",                  "error": ""              }          ]      }  }

---

## p.13 — HS Code

Document Version :1.12 PRAL © 2025 – All rights reserved Page 13 of 51    4.1.4. Sample JSON Invalid Response 1:         {        "dated": "2025-05-13 13:09:05",        "validationResponse": {            "statusCode": "01",            "status": "Invalid",            "errorCode": "0052",            "error": "Provide proper HS Code with invoice no. null",            "invoiceStatuses": null        }    }    4.1.5. Sample JSON Invalid Response 2:         {        "dated": "2025-05-13 13:10:00",        "validationResponse": {            "statusCode": "00",            "status": "invalid",            "error": "",            "invoiceStatuses": [                {                    "itemSNo": "1",                    "statusCode": "01",

---

## p.14 — status

Document Version :1.12 PRAL © 2025 – All rights reserved Page 14 of 51                    "status": "Invalid",                    "invoiceNo": null,                    "errorCode": "0046",                    "error": "Provide rate."                }            ]        }    }      S. No Field Message  1. Invoice Number Invoice Number issued by FBR System  2. Status Code 00 – Valid  01 – Invalid  3. Exception Details of the errors  4. Invoice Status Item Serial Number  Statuscode (00 valid, 01 Invalid)  Status (“Valid or invalid)  Invoice Number (Invoice Number Issued by FBR  System)  Error Code  Remarks:     4.1.6. HTTP Status Codes:   S. No Status Code Message  1. 200 Ok  2. 401 Unauthorized  3. 500 Internal Server Error (Contact Administrator)

---

## p.15 — validateinvoicedata

Document Version :1.12 PRAL © 2025 – All rights reserved Page 15 of 51    4.2. Web method for Digital Invoicing - Validate  The second web method (validateinvoicedata) will be used on a real time basis. API  consumer will have to send object model mentioned below. This method will take  following parameters and will return Json response as shown in example below.     4.2.1. Sample JSON Data (For Sandbox Only):  Input Parameters of the first web method validate) will be as follows:  Note: Invoice Header will only be added once in the object model.  Sandbox URL: https://gw.fbr.gov.pk/di_data/v1/di/validateinvoicedata_sb    {      "invoiceType": "Sale Invoice",        "invoiceDate": "2025-04-21",        "sellerNTNCNIC": "….7 or 13 digit of seller NTN/CNIC….",      "sellerBusinessName": "Company 8",        "sellerProvince": "Sindh",        "sellerAddress": "Karachi",        "buyerNTNCNIC": "….7 or 13 digit of buyer NTN/CNIC….",        "b

---

## p.16 — SRO

RAL © 2025 – All rights reserved Page 16 of 51                "quantity": 1.0000,                "totalValues": 0.00,                "valueSalesExcludingST":1000.00,                "fixedNotifiedValueOrRetailPrice":0.00,                "salesTaxApplicable": 180.00,                "salesTaxWithheldAtSource":0.00,                "extraTax": 0.00,                "furtherTax": 120.00,                "sroScheduleNo": "",                "fedPayable": 0.00,                "discount": 0.00,                "saleType": "Goods at standard rate (default)",                "sroItemSerialNo": ""            }        ]    }

---

## p.17 — validateinvoicedata

Document Version :1.12 PRAL © 2025 – All rights reserved Page 17 of 51    4.2.2. Sample JSON Data (For Production):  Input Parameters of the first web method validate) will be as follows:  Note: Invoice Header will only be added once in the object model.  Production URL: https://gw.fbr.gov.pk/di_data/v1/di/validateinvoicedata  {      "invoiceType": "Sale Invoice",      "invoiceDate": "2025-04-21",      "sellerNTNCNIC": "….7 or 13 digit of seller NTN/CNIC….",      "sellerBusinessName": "Company 8",      "sellerProvince": "Sindh",      "sellerAddress": "Karachi",      "buyerNTNCNIC": "….7 or 13 digit of buyer NTN/CNIC….",      "buyerBusinessName": "FERTILIZER MANUFAC IRS NEW",      "buyerProvince": "Sindh",      "buyerAddress": "Karachi",      "buyerRegistrationType": "Unregistered",      "invoiceRefNo": "",          "items": [          {              "hsCode": "0101.2100",              "productDescription": "product Description",              "rate": "18%",              "uoM": "Numbers, pieces, units",              "quantity": 1.0000,              "totalValues": 0.00,              "valueSales

---

## p.18 — SRO

Document Version :1.12 PRAL © 2025 – All rights reserved Page 18 of 51                "furtherTax": 120.00,              "sroScheduleNo": "SRO123",              "fedPayable": 0.00,              "discount": 0.00,              "saleType": "Goods at standard rate (default)",              "sroItemSerialNo": ""          }      ]  }  Invoice Field Description     JSON Field Json Data  Type Required Sample Data Description  InvoiceType string Required "Sale Invoice" • Sales Invoice  • Debit Note  invoiceDate date Required "2025-04-21" Date of Invoice  Issuance  sellerNTNCNIC string Required "0786909" Seller NTN/CNIC  sellerBusinessName string Required "Company 8" Seller Business Name  sellerProvince string Required "Sindh"   Seller province  (province from  reference API 5.1)  sellerAddress string Required "Karachi" Seller business  Address  buyerNTNCNIC string  Required  (Optional in  case of  Unregistered)  100000

---

## p.19 — UOM

Refer to 9. Scenarios  for Sandbox Testing)    Invoice Items Field Description     JSON Field  Json  Data  Type  required sample data Description  hsCode String Required "0101.2100" Harmonized System (HS) Code  of the product.  productDescription String Required "product  Description"  Details of the product or  service sold.  rate String Required 18% Tax Rate (ratE_DESC from  reference API 5.8)  uoM String Required  "Numbers,  pieces,  units"  Unit of Measurement (uom  from reference API 5.6)  quantity Number  (Decimal) Required 1.0000 Quantity of the item sold  totalValues Number  (Decimal) Required 0.00 Total Sales Value (Including  Tax)  valueSalesExcludingST Number  (Decimal) Required 1000.00 Sales Value Excluding sales tax  fixedNotifiedValueOrRetailPrice Number  (Decimal) Required 0.00 Notified fixed price or retail  price,  (Item Based)  salesTaxApplicable Number  (Decimal) Required 180.00  Amount of Sales Tax/ FED in  sales tax mode  (Excluding Further & Extra tax)  salesTaxWithheldAtSource Number  (Decimal) Required 0.00 Sales Tax Withheld at source  extraTax Number  (Decimal) Optional 0.00 Any Extra Tax (if applicable)  furtherTax Number  (Decimal) Optional 120.00 Furthe

---

## p.20 — SRO

Document Version :1.12 PRAL © 2025 – All rights reserved Page 20 of 51    discount Number  (Decimal) Optional 70.00 Any Discount (if applicable)  saleType String Required  "Goods at  standard rate  (default)"  Type of Sale  sroItemSerialNo String Optional "" Item serial number in SRO    4.2.3. Sample Json Response (In Case of Valid):  {      "dated": "2025-05-13 13:13:07",        "validationResponse": {            "statusCode": "00",            "status": "Valid",            "errorCode": null,            "error": "",            "invoiceStatuses": [              {                  "itemSNo": "1",                    "statusCode": "00",                    "status": "Valid",                    "errorCode": null,                    "error": ""              }          ]      }    }

---

## p.21 — status

Document Version :1.12 PRAL © 2025 – All rights reserved Page 21 of 51      4.2.4. Sample Json Response (In Case of Invalid):  {        "dated": "2025-05-13 13:13:54",        "validationResponse": {            "statusCode": "00",            "status": "Invalid",            "errorCode": null,            "error": "",            "invoiceStatuses": [                {                    "itemSNo": "1",                    "statusCode": "01",                    "status": "Invalid",                    "errorCode": "0046",                    "error": "Provide rate."                }            ]        }    }

---

## p.22 — UOM

thorized  3. 500 Internal Server Error (Contact Administrator)    5. Digital Invoicing Reference APIs   Web method for Digital Invoicing – Province Code   Web method for Digital Invoicing – Document Type   Web method for Digital Invoicing – Item Code   Web method for Digital Invoicing – SRO item ID   Web method for Digital Invoicing – Transaction Type ID   Web method for Digital Invoicing – UOM ID   Web method for Digital Invoicing – SRO ID   Web method for Digital Invoicing – Sale Type To Rate   Web method for Digital Invoicing – HS_UOM   Web method for Digital Invoicing – SRO item ID    Web method for Digital Invoicing – STATL   Web method for Digital Invoicing – STATL (Get_Reg_Type)

---

## p.23 — status

N Data:               API requires no request input.        5.1.2. Sample Json Response:        [ {          "stateProvinceCode": 7,          "stateProvinceDesc": "PUNJAB"      },      {          "stateProvinceCode": 8,          "stateProvinceDesc": "SINDH"      }  ]          S. No Field Description  1. StateprovinceCode Province code  2. stateprovinceDesc Description on the province  5.1.3. Http Status Codes:   S. No Status Code Message  1. 200 Ok  2. 401 Unauthorized  3. 500 Internal Server Error (Contact Administrator)        5.2. Web method for Digital Invoicing – Document Type ID  This Web method (doctypecode) HTTP meth Get will be used on a real time basis. API  consumer will have to send object model mentioned below. This method will take  following parameters and will return Json response as shown in example below.   URL: https://gw.fbr.gov.pk/pdi/v1/doctypecode

---

## p.24 — status

2.1. Sample JSON Data:               API requires no request input.        5.2.2. Sample Json Response:    [{          "docTypeId": 4,          "docDescription": "Sale Invoice"      },      {          "docTypeId": 9,          "docDescription": "Debit Note"      }]      S. No Field Description  1. docTypeId Id for the document type  2. docDescription Description of the document type    5.2.3. Http Status Codes:   S. No Status Code Message  1. 200 Ok  2. 401 Unauthorized  3. 500 Internal Server Error (Contact Administrator)

---

## p.25 — HS Code

Y FOR SOIL PREPARATION OR  CULTI- VATION; LAWN OR SPORTS GROUND ROLLERS. - CHISEL  PLOUGHS"      },      {          "hS_CODE": "0304.7400",  "description": "FISH AND CRUSTACEANS, MOLLUSCS AND OTHER  AQUATIC INVERTEBRATES - FISH FILLETS AND OTHER FISH MEAT  (WHETHER OR NOT MINCED), FRESH, CHILLED OR FROZEN. - HAKE  (MERLUCCIUS SPP., UROPHYCIS SPP.)"      }]      S. No Field Description  1. Hs_Code HS Code  2. description Description of the HSCode    5.3.3. Http Status Codes:   S. No Status Code Message  1. 200 Ok  2. 401 Unauthorized  3. 500 Internal Server Error (Contact Administrator)

---

## p.26 — SRO

Document Version :1.12 PRAL © 2025 – All rights reserved Page 26 of 51    5.4. Web method for Digital Invoicing – SRO Item ID  This Web method (sroitemcode) HTTP meth Get will be used on a real time basis. API  consumer will have to send object model mentioned below. This method will take  following parameters and will return Json response as shown in example below.   URL: https://gw.fbr.gov.pk/pdi/v1/sroitemcode    5.4.1. Sample JSON Data:               API requires no request input.    5.4.2. Sample Json Response:         [      {          "srO_ITEM_ID": 724,          "srO_ITEM_DESC": "9"      },      {          "srO_ITEM_ID": 728,          "srO_ITEM_DESC": "1"      }  ]  S. No Field Description  1. Sro_ITEM_ID SRO item id  2. srO_ITEM_DESC SRO Item Description      5.4.3. Http Status Codes:   S. No Status Code Message  1. 200 Ok  2. 401 Unauthorized  3. 500 Internal Server Error (Contact Administra

---

## p.27 — status

goods"      },      {          "transactioN_TYPE_ID": 87,          "transactioN_DESC": "Special procedure cottonseed"      },      {          "transactioN_TYPE_ID": 111,          "transactioN_DESC": "Electricity Supplied to marble/granite  industry"      }  ]  S. No Field Description  1. transactioN_TYPE_ID Transaction type id  2. transaction_DESC Description of the transaction type  5.5.3. Http Status Codes:   S. No Status Code Message  1. 200 Ok  2. 401 Unauthorized  3. 500 Internal Server Error (Contact Administrator)

---

## p.28 — UOM

Document Version :1.12 PRAL © 2025 – All rights reserved Page 28 of 51    5.6. Web method for Digital Invoicing – ID of the UOM  This Web method (uom) HTTP meth Get will be used on a real time basis. API consumer  will have to send object model mentioned below. This method will take following  parameters and will return Json response as shown in example below.   URL: https://gw.fbr.gov.pk/pdi/v1/uom    5.6.1. Sample JSON Data:               API requires no request input.    5.6.2. Sample Json Response:         [     {          "uoM_ID": 77,          "description": "Square Metre"      },      {          "uoM_ID": 13,          "description": "KG"      }  ]  S. No Field Description  1. UOM_ID ID of the UOM  2. Description Description of the UOM  5.6.3. Http Status Codes:   S. No Status Code Message  1. 200 Ok  2. 401 Unauthorized  3. 500 Internal Server Error (Contact Administrator)

---

## p.29 — SRO

Document Version :1.12 PRAL © 2025 – All rights reserved Page 29 of 51    5.7. Web method for Digital Invoicing – SRO Schedule  This Web method (srosched) HTTP meth Get will be used on a real time basis. API  consumer will have to send object model mentioned below. This method will take  following parameters and will return Json response as shown in example below.   URL: https://gw.fbr.gov.pk/pdi/v1/SroSchedule?rate_id=413&date=04-Feb- 2024&origination_supplier_csv=1          5.7.1. Sample JSON Data:               API requires no request input.    5.7.2. Sample Json Response:         [      {          "srO_ID": 7,          "srO_DESC": "Zero Rated Gas"      },      {          "srO_ID": 8,          "srO_DESC": "5th Schedule"      }    ]  S. No Field Description  1. SRO_ID ID of the SRO  2. srO_DESC Description of the SRO  5.7.3. Http Status Codes:   S. No Status Code Message  1. 200 Ok  2. 401 Unauthori

---

## p.30 — status

.8.2. Sample Json Response:         [      {          "ratE_ID": 734,          "ratE_DESC": "18% along with rupees 60 per kilogram",          "ratE_VALUE": 18      }  ,      {          "ratE_ID": 280,          "ratE_DESC": "0%",          "ratE_VALUE": 0      }  ]  S. No Field Description  1. Rate_ID ID of the rate  2. rate_DESC Description of the rate  3. Rate_VALUE Value of the rate  5.8.3. Http Status Codes:   S. No Status Code Message  1. 200 Ok  2. 401 Unauthorized  3. 500 Internal Server Error (Contact Administrator)

---

## p.31 — HS Code

Document Version :1.12 PRAL © 2025 – All rights reserved Page 31 of 51    5.9. Web method for Digital Invoicing – HS Code with UOM  This Web method (HS_UOM) HTTP method Get will be used on a real time basis. API  consumer will have to send object model mentioned below. This method will take  following parameters and will return Json response as shown in example below.   URL: https://gw.fbr.gov.pk/pdi/v2/HS_UOM?hs_code=5904.9000&annexure_id=3      5.9.1. Sample JSON Data:               API requires the following input as a query string.  S. No Field Description  1. Hs_code HS code  2. Annexureid Sales annexure id    5.9.2. Sample Json Response:         [      {          "uoM_ID": 77,          "description": "Square Meter"      }  ]      ]  S. No Field Description  1. uoM_ID ID of the unit of measure  2. description Description of the unit of measure  5.9.3. Http Status Codes:   S. No Status Code Messag

---

## p.32 — SRO

Document Version :1.12 PRAL © 2025 – All rights reserved Page 32 of 51      5.10. Web method for Digital Invoicing – SRO Item ID  This Web method (SROItem) HTTP meth Get will be used on a real time basis. API consumer  will have to send object model mentioned below. This method will take following  parameters and will return Json response as shown in example below.   URL: https://gw.fbr.gov.pk/pdi/v2/SROItem?date=2025-03-25&sro_id=389    5.10.1. Sample JSON Data:               API requires the following input as a query string.  S. No Field Description  1. Date Date  2. Sro_id Sro id         5.10.2. Sample Json Response:         [      {          "srO_ITEM_ID": 17853,          "srO_ITEM_DESC": "50"      },      {          "srO_ITEM_ID": 17854,          "srO_ITEM_DESC": "51"      }    ]  S. No Field Description  1. Sro_ITEM_ID Item id  2. Sro_ITEM_DESC Description of the Item  5.10.3. Http Status Codes:

---

## p.33 — status

Invoicing – STATL  This Web method (statl) HTTP meth Get will be used on a real time basis. API consumer  will have to send object model mentioned below. This method will take following  parameters and will return Json response as shown in example below.   URL: https://gw.fbr.gov.pk/dist/v1/statl       Sample JSON Request:  Request: {"regno":"0788762","date":"2025-05-18"}    Response:     {      "status code": "01",        "status": "In-Active"  }      or    {      "status code": "02",        "status": "In-Active"  }

---

## p.34 — status

al Invoicing – STATL  This Web method (Get_Reg_Type) HTTP meth Get will be used on a real time basis. API  consumer will have to send object model mentioned below. This method will take  following parameters and will return Json response as shown in example below.   URL: https://gw.fbr.gov.pk/dist/v1/Get_Reg_Type     Sample JSON Request:    {"Registration_No":"0788762"}    Response:     {        "statuscode":  "01",        "REGISTRATION_NO": "0788762",        "REGISTRATION_TYPE": "unregistered"    }    or    {        "statuscode": "00",        "REGISTRATION_NO": "0788762",        "REGISTRATION_TYPE": "Registered"    }

---

## p.35 — QR

Document Version :1.12 PRAL © 2025 – All rights reserved Page 35 of 51    6. Digital Invoicing Logo & QR Code Printing  The below Digital Invoicing System logo and QR code must be printed on each invoice issued by  the taxpayers.            Ensure the following specifications for QR Code Printing:     QR Code Version: 2.0 (25×25)  QR Code Dimensions: 1.0 x 1.0 Inch.  Use FBR Digital Invoicing System image to print on receipts

---

## p.36 — HS Code

type cannot be empty, please  provide valid Buyer Registration type  0011 Provide invoice type. Invoice type cannot be empty, please provide valid  invoice type  0013 Provide valid Sale type. Sale type cannot be empty/null, please provide valid  sale type  0018 Please provide Sales Tax/FED in ST  Mode  Sales Tax/FED cannot be empty, please valid provide  Sales Tax/FED  0019 Please provide HSCode  HS Code cannot be empty, please provide valid HS  Code  0020 Please provide Rate  Rate field cannot be empty, please provide Rate  0021 Please provide Value of Sales Excl. ST  /Quantity    Value of Sales Excl. ST /Quantity cannot be empty,  Please provide valid Value of Sales Excl. ST /Quantity

---

## p.38 — HS Code

Document Version :1.12 PRAL © 2025 – All rights reserved Page 38 of 51    0042 Provide invoice date. Invoice date cannot be empty, please provide invoice  date.  0043 Provide valid Date. Invoice date is not valid, please provide valid invoice  date.  0044 Provide HS Code. HS Code cannot be empty, please provide HS Code  0046 Provide rate. Rate cannot be empty, please provide valid rate as per  selected Sales Type.  0050  Please provide valid Sales Tax  withheld. For sale type 'Cotton  ginners', Sales Tax Withheld must be  equal to Sales Tax or zero  Please provide valid Sales Tax withheld. For sale type  'Cotton ginners', Sales Tax Withheld must be equal to  Sales Tax or zero  0052 Please provide valid HS Code against  invoice no:  HS Code that does not match with provided sale type,  Please provide valid HS Code against sale type  0053 Provided buyer registration type is  invalid  Buyer Registration Type is invalid, please provide valid  Buyer Registration Type  0055 Please Provide ST Withheld as WH  Agent  Sales tax withheld cannot be empty or in

---

## p.39 — Sale Type

r in alphanumeric format. For example:  Inv-001  0089 Please provide FED Charged FED Charged cannot be empty, please provide valid  FED Charged  0090 Please provide Fixed / notified value  or Retail Price  Fixed / notified value or Retail Price cannot be empty,  please provide valid Fixed / notified value or Retail  Price  0091 Extra tax must be empty. Extra tax must be empty.  0092 Provide Valid Sale Type. Purchase type cannot be empty, please provide valid  purchase type  0093 Selected Sale Type are not allowed  to Manufacturer.  Selected Sale is are not allowed to Manufacturer.  Please select proper sale type  0095 Please provide Extra Tax Extra Tax cannot be empty, please provide valid extra  tax

---

## p.40 — HS Code

Document Version :1.12 PRAL © 2025 – All rights reserved Page 40 of 51    0096 For selected HSCode only KWH UOM  is allowed. For provided HS Code, only KWH UOM is allowed  0097 Provide UOM KG. Please provide UOM in KG  0098 Please provide Quantity / Electricity  Units  Quantity / Electricity Unit cannot be empty, please  provide valid Quantity / Electricity Unit  0099 Provide uom. UOM is not valid. UOM must be according to given HS  Code  0100 Cotton Ginners allowed against  registered buyers only.  Registered user cannot add sale invoice. Only cotton  ginner sale type is allowed for registered users.  0101 Please Use Toll Manufacturing Sale  Type for Steel Sector.  Sale type is not selected properly, please use Toll  Manufacturing Sale Type for Steel Sector.  0102 Calculated tax not matched in 3rd  schedule  The calculated sales tax not calculated as per 3rd  schedule calculation formula  0103 The calculated tax for Potassi

---

## p.41 — token

Document Version :1.12 PRAL © 2025 – All rights reserved Page 41 of 51    0401  The provided seller NTN/CNIC does  not have a valid or authorized access  token  Unauthorized access: Provided seller registration  number is not 13 digits (CNIC) or 7 digits (NTN) or the  authorized token does not exist against seller  registration number  0402  The provided buyer NTN/CNIC does  not have a valid or authorized access  token  Unauthorized access: Provided buyer registration  number is not 13 digits (CNIC) or 7 digits (NTN) or the  authorized token does not exist against buyer  registration number

---

## p.42 — HS Code

yer name  0161 Invoice Date must be greater or  equal to {0}   Invoice Date must be greater or equal to original sale  invoice date  0162 Provide Sale Type. Sale Type cannot be empty/Invalid, please provide  valid Sale Type  0163 Selected Sale Type are not allowed  to Manufacturer. Provided Sale Type is not allowed for Manufacturer.  0164 For selected HSCode only KWH UOM  is allowed. For provided HS Code, only KWH UOM is allowed  0165 Provide UOM KG. Please provide UOM in KG  0166 Please provide Quantity / Electricity  Units  Quantity / Electricity Unit cannot be empty, please  provide valid Quantity / Electricity Unit  0167 Provide Value of Sales Excl. ST Value of Sales Excl. ST cannot be empty/Invalid, please  provide valid Value of Sales Excl. ST  0168 Cotton Ginners allowed against  registered buyers only.  Only cotton ginner purchase type is allowed for  registered users.  0169 STWH can only be created for  GOV/FTN Holders.  User is not FTN holder, STWH can only be created for  GOV/FTN Holders without purchase invoice.  0170 If Value of Sales Excl. ST greater than  {0}. Rate {1} not allowed.  If Value of Sales Excl. ST greater than 20000 than rate  5% is not allowed.  0171  Yo

---

## p.43 — HS Code

yer name  0161 Invoice Date must be greater or  equal to {0}   Invoice Date must be greater or equal to original sale  invoice date  0162 Provide Sale Type. Sale Type cannot be empty/Invalid, please provide  valid Sale Type  0163 Selected Sale Type are not allowed  to Manufacturer. Provided Sale Type is not allowed for Manufacturer.  0164 For selected HSCode only KWH UOM  is allowed. For provided HS Code, only KWH UOM is allowed  0165 Provide UOM KG. Please provide UOM in KG

---

## p.45 — HS Code

yer name  0161 Invoice Date must be greater or  equal to {0}   Invoice Date must be greater or equal to original sale  invoice date  0162 Provide Sale Type. Sale Type cannot be empty/Invalid, please provide  valid Sale Type  0163 Selected Sale Type are not allowed  to Manufacturer. Provided Sale Type is not allowed for Manufacturer.  0164 For selected HSCode only KWH UOM  is allowed. For provided HS Code, only KWH UOM is allowed  0165 Provide UOM KG. Please provide UOM in KG  0166 Please provide Quantity / Electricity  Units  Quantity / Electricity Unit cannot be empty, please  provide valid Quantity / Electricity Unit  0167 Provide Value of Sales Excl. ST Value of Sales Excl. ST cannot be empty/Invalid, please  provide valid Value of Sales Excl. ST  0168 Cotton Ginners allowed against  registered buyers only.  Only cotton ginner purchase type is allowed for  registered users.  0169 STWH can only be created for  GOV/FTN Holders.  User is not FTN holder, STWH can only be created for  GOV/FTN Holders without purchase invoice.  0170 If Value of Sales Excl. ST greater than  {0}. Rate {1} not allowed.  If Value of Sales Excl. ST greater than 20000 than rate  5% is not allowed.  0171  Yo

---

## p.46 — Sale Type

Document Version :1.12 PRAL © 2025 – All rights reserved Page 46 of 51    9. Scenarios for Sandbox Testing  Scenario Description Sale Type (Purchase type in case of  Cotton Ginners)  SN001 Goods at standard rate to registered buyers Goods at Standard Rate (default)  SN002 Goods at standard rate to unregistered buyers Goods at Standard Rate (default)  SN003 Sale of Steel (Melted and Re-Rolled) Steel Melting and re-rolling  SN004 Sale by Ship Breakers Ship breaking  SN005 Reduced rate sale Goods at Reduced Rate  SN006 Exempt goods sale Exempt Goods  SN007 Zero rated sale Goods at zero-rate  SN008 Sale of 3rd schedule goods 3rd Schedule Goods  SN009 Cotton Spinners purchase from Cotton Ginners  (Textile Sector) Cotton Ginners  SN010 Telecom services rendered or provided Telecommunication services  SN011 Toll Manufacturing sale by Steel sector Toll Manufacturing  SN012 Sale of Petroleum products Petroleum Products  SN01

---
