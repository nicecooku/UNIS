#ifndef _UCBioAPI_FASTSEARCH_EX_H
#define _UCBioAPI_FASTSEARCH_EX_H

#include "UCBioAPI_Basic.h"
#include "UCBioAPI_Type.h"
#include "UCBioAPI_FastSearch.h"
#include "UCBioAPI_FastSearchTypeEx.h"
#include "UCBioAPI_Error.h"

#ifdef __cplusplus
extern "C" {
#endif

#ifndef _UCBioAPI_LOAD_LIBRARY

   /* Extension Functions */   

   /* Add Funtion */
   UCBioAPI_RETURN UCBioAPI UCBioAPI_AddFIRToFastSearchDBEx(
                 UCBioAPI_HANDLE                         hHandle, 
                 const UCBioAPI_INPUT_FIR_PTR            pInputFIR,
                 UCBioAPI_UINT8*                         szUserID,
                 UCBioAPI_UINT32                         nUserIDLen,
                 UCBioAPI_BOOL                           bIsWideChar,
                 UCBioAPI_FASTSEARCH_SAMPLE_INFO_EX_PTR  pSampleInfoEx);

   /* Remove Functions */
   UCBioAPI_RETURN UCBioAPI UCBioAPI_RemoveFpFromFastSearchDBEx(
                 UCBioAPI_HANDLE                    hHandle,
                 UCBioAPI_FASTSEARCH_FP_INFO_EX_PTR pFpInfoEx);
   UCBioAPI_RETURN UCBioAPI UCBioAPI_RemoveUserFromFastSearchDBEx(
                 UCBioAPI_HANDLE                    hHandle,
                 UCBioAPI_UINT8*                    szUserID,
                 UCBioAPI_UINT32                    nUserIDLen,
                 UCBioAPI_BOOL                      bIsWideChar);
        
   /* Searching Functions */
   UCBioAPI_RETURN UCBioAPI UCBioAPI_IdentifyFIRFromFastSearchDBEx(
                 UCBioAPI_HANDLE                    hHandle, 
                 const UCBioAPI_INPUT_FIR_PTR       pInputFIR,
                 UCBioAPI_FIR_SECURITY_LEVEL        nSecuLevel,
                 UCBioAPI_UINT32*                   pFormat,
                 UCBioAPI_FASTSEARCH_FP_INFO_PTR    pFpInfo,
                 UCBioAPI_FASTSEARCH_FP_INFO_EX_PTR pFpInfoEx,
                 UCBioAPI_FASTSEARCH_CALLBACK_INFO_PTR_0  pCallbackInfo0);

   UCBioAPI_RETURN UCBioAPI UCBioAPI_VerifyFIRFromFastSearchDB(
                 UCBioAPI_HANDLE                    hHandle, 
                 UCBioAPI_UINT32                    nUserID,   // for nFormat = 1
                 const UCBioAPI_INPUT_FIR_PTR       pInputFIR,
                 UCBioAPI_FIR_SECURITY_LEVEL        nSecuLevel,
                 UCBioAPI_BOOL*                     pbResult,
                 UCBioAPI_FASTSEARCH_FP_INFO_PTR    pFpInfo);

   UCBioAPI_RETURN UCBioAPI UCBioAPI_VerifyFIRFromFastSearchDBEx(
                 UCBioAPI_HANDLE                    hHandle, 
                 UCBioAPI_UINT8*                    szUserID,   // for nFormat = 2
                 UCBioAPI_UINT32                    nUserIDLen,
                 UCBioAPI_BOOL                      bIsWideChar,
                 const UCBioAPI_INPUT_FIR_PTR       pInputFIR,
                 UCBioAPI_FIR_SECURITY_LEVEL        nSecuLevel,
                 UCBioAPI_BOOL*                     pbResult,
                 UCBioAPI_FASTSEARCH_FP_INFO_EX_PTR pFpInfoEx);

   /* Check Functions */
   UCBioAPI_RETURN UCBioAPI UCBioAPI_GetFpInfoFromFastSearchDBEx(
                 UCBioAPI_HANDLE                      hHandle, 
                 UCBioAPI_UINT32                      nDataIndex,
                 UCBioAPI_UINT32*                     pFormat,
                 UCBioAPI_FASTSEARCH_FP_INFO_PTR      pFpInfo,
                 UCBioAPI_FASTSEARCH_FP_INFO_EX_PTR   pFpInfoEx);
   UCBioAPI_RETURN UCBioAPI UCBioAPI_CheckFpExistInFastSearchDBEx(
                 UCBioAPI_HANDLE                      hHandle, 
                 UCBioAPI_FASTSEARCH_FP_INFO_EX_PTR   pFpInfoEx,
                 UCBioAPI_BOOL*                       pExist);

#endif/* _UCBioAPI_LOAD_LIBRARY */
   
   /* Extension Functions */   

   /* Add Funtion */
   typedef UCBioAPI_RETURN (UCBioAPI *FP_UCBioAPI_AddFIRToFastSearchDBEx)(
                 UCBioAPI_HANDLE                         hHandle, 
                 const UCBioAPI_INPUT_FIR_PTR            pInputFIR,
                 UCBioAPI_UINT8*                         szUserID,
                 UCBioAPI_UINT32                         nUserIDLen,
                 UCBioAPI_FASTSEARCH_SAMPLE_INFO_EX_PTR  pSampleInfoEx);

   /* Remove Functions */
   typedef UCBioAPI_RETURN (UCBioAPI *FP_UCBioAPI_RemoveFpFromFastSearchDBEx)(
                 UCBioAPI_HANDLE                    hHandle,
                 UCBioAPI_FASTSEARCH_FP_INFO_EX_PTR pFpInfoEx);
   typedef UCBioAPI_RETURN (UCBioAPI *FP_UCBioAPI_RemoveUserFromFastSearchDBEx)(
                 UCBioAPI_HANDLE                    hHandle,
                 UCBioAPI_UINT8*                    szUserID,
                 UCBioAPI_UINT32                    nUserIDLen);
        
   /* Searching Funtions */
   typedef UCBioAPI_RETURN (UCBioAPI *FP_UCBioAPI_IdentifyFIRFromFastSearchDBEx)(
                 UCBioAPI_HANDLE                    hHandle, 
                 const UCBioAPI_INPUT_FIR_PTR       pInputFIR,
                 UCBioAPI_FIR_SECURITY_LEVEL        nSecuLevel,
                 UCBioAPI_UINT32*                   pFormat,
                 UCBioAPI_FASTSEARCH_FP_INFO_PTR    pFpInfo,
                 UCBioAPI_FASTSEARCH_FP_INFO_EX_PTR pFpInfoEx,
                 UCBioAPI_FASTSEARCH_CALLBACK_INFO_PTR_0  pCallbackInfo0);

   typedef UCBioAPI_RETURN (UCBioAPI *FP_UCBioAPI_VerifyFIRFromFastSearchDB)(
                 UCBioAPI_HANDLE                    hHandle, 
                 UCBioAPI_UINT32                    nUserID,   // for nFormat = 1
                 const UCBioAPI_INPUT_FIR_PTR       pInputFIR,
                 UCBioAPI_FIR_SECURITY_LEVEL        nSecuLevel,
                 UCBioAPI_BOOL*                     pbResult,
                 UCBioAPI_FASTSEARCH_FP_INFO_PTR    pFpInfo);

   typedef UCBioAPI_RETURN (UCBioAPI *FP_UCBioAPI_VerifyFIRFromFastSearchDBEx)(
                 UCBioAPI_HANDLE                    hHandle, 
                 UCBioAPI_UINT8*                    szUserID,   // for nFormat = 2
                 UCBioAPI_UINT32                    nUserIDLen,
                 UCBioAPI_BOOL                      bIsWideChar,
                 const UCBioAPI_INPUT_FIR_PTR       pInputFIR,
                 UCBioAPI_FIR_SECURITY_LEVEL        nSecuLevel,
                 UCBioAPI_BOOL*                     pbResult,
                 UCBioAPI_FASTSEARCH_FP_INFO_EX_PTR pFpInfoEx);

   /* Check Functions */
   typedef UCBioAPI_RETURN (UCBioAPI *FP_UCBioAPI_GetFpInfoFromFastSearchDBEx)(
                 UCBioAPI_HANDLE                      hHandle, 
                 UCBioAPI_UINT32                      nDataIndex,
                 UCBioAPI_UINT32*                     pFormat,
                 UCBioAPI_FASTSEARCH_FP_INFO_PTR      pFpInfo,
                 UCBioAPI_FASTSEARCH_FP_INFO_EX_PTR   pFpInfoEx);
   typedef UCBioAPI_RETURN (UCBioAPI *FP_UCBioAPI_CheckFpExistInFastSearchDBEx)(
                 UCBioAPI_HANDLE                      hHandle, 
                 UCBioAPI_FASTSEARCH_FP_INFO_EX_PTR   pFpInfoEx,
                 UCBioAPI_BOOL*                       pExist);

#ifdef __cplusplus
}
#endif

#endif/* _UCBioAPI_FASTSEARCH_EX_H */
