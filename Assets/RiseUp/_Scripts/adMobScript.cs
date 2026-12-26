using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GoogleMobileAds.Api;
using EasyUI.Toast;
using UnityEngine.SceneManagement;
using System;

public class adMobScript : MonoBehaviour
{
    public static adMobScript instance;
    //[SerializeField] MainMenuGUI mainMenu;
    //[SerializeField] PhotonGameManager gameScene;

    //dummy ids
    //    string appID = "YOUR_ADMOB_APP_ID";

    //#if UNITY_ANDROID
    //    string bannerID = "YOUR_ADMOB_AD_UNIT_ID";
    //    string interstitialID = "YOUR_ADMOB_AD_UNIT_ID";
    //    string rewardedID = "YOUR_ADMOB_AD_UNIT_ID";
    //    string nativeID = "YOUR_ADMOB_AD_UNIT_ID";



    

    // original ids
    string appID = "YOUR_ADMOB_APP_ID";

#if UNITY_ANDROID
    string bannerID = "YOUR_ADMOB_AD_UNIT_ID";
    string interstitialID = "YOUR_ADMOB_AD_UNIT_ID";
    string rewardedID = "YOUR_ADMOB_AD_UNIT_ID";
    string nativeID = "YOUR_ADMOB_AD_UNIT_ID";

#elif UNITY_IOS
    string bannerID = "";
    string interstitialID = "";
    string rewardedID = "";
    string nativeID = "";
#endif

    BannerView bannerView;
    InterstitialAd interstitialAd;
    RewardedAd rewardedAd;


    private void Start()
    {
        instance = this;

        MobileAds.RaiseAdEventsOnUnityMainThread = true;
        MobileAds.Initialize(InitializationStatus =>
        {
            print("ads are initialized");
        });
        loadInterstitial();
        loadRewarded();
    }



    #region banner

    public void LoadBannerAd()
    {
        //create a banner
        createBannerView();
        //listen to banner events
        listenToBannerEvents();
        //load banner
        if (bannerView != null)
        {
            createBannerView();
        }

        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob-sample");

        Debug.Log("loading banner ad ");
        bannerView.LoadAd(adRequest); // show banner ad on the screen

    }

    public void createBannerView()
    {
        if (bannerView != null)
        {
            destroyBannerAd();
        }
        bannerView = new BannerView(bannerID, AdSize.Banner, AdPosition.Bottom);
    }

    public void listenToBannerEvents()
    {
        // Raised when an ad is loaded into the banner view.
        bannerView.OnBannerAdLoaded += () =>
        {
            Debug.Log("Banner view loaded an ad with response : "
                + bannerView.GetResponseInfo());
        };
        // Raised when an ad fails to load into the banner view.
        bannerView.OnBannerAdLoadFailed += (LoadAdError error) =>
        {
            Debug.LogError("Banner view failed to load an ad with error : "
                + error);
        };
        // Raised when the ad is estimated to have earned money.
        bannerView.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log(String.Format("Banner view paid {0} {1}.",
                adValue.Value,
                adValue.CurrencyCode));
        };
        // Raised when an impression is recorded for an ad.
        bannerView.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Banner view recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        bannerView.OnAdClicked += () =>
        {
            Debug.Log("Banner view was clicked.");
        };
        // Raised when an ad opened full screen content.
        bannerView.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Banner view full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        bannerView.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Banner view full screen content closed.");
        };
    }
    public void destroyBannerAd()
    {
        if (bannerView != null)
        {
            Debug.Log("destroying the banner ad");
            bannerView.Destroy();
            bannerView = null;
        }
    }

    #endregion



    #region interstitial
    public void loadInterstitial()
    {
        if (interstitialAd != null)
        {
            interstitialAd.Destroy();
            interstitialAd = null;
        }
        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob-sample");



        InterstitialAd.Load(interstitialID, adRequest, (InterstitialAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                EasyUI.Toast.Toast.Show("Ad failed to load!", 2f);
                print("Interstitial ad failed to load" + error);
                return;
            }

            print("interstitial ad loaded" + ad.GetResponseInfo());
            interstitialAd = ad;
            InterstitialEvents(interstitialAd);
        });


    }

    public void showInterstitialAd()
    {
        if (interstitialAd != null && interstitialAd.CanShowAd())
        {
            interstitialAd.Show();
        }
        else
        {
            loadInterstitial();
            interstitialAd.Show();

        }

    }

    public void InterstitialEvents(InterstitialAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        interstitialAd.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log("Interstitial ad paid {0} {1}." +
                adValue.Value +
                adValue.CurrencyCode);
        };
        // Raised when an impression is recorded for an ad.
        interstitialAd.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Interstitial ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        interstitialAd.OnAdClicked += () =>
        {
            Debug.Log("Interstitial ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        interstitialAd.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Interstitial ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        interstitialAd.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Interstitial ad full screen content closed.");
        };
        // Raised when the ad failed to open full screen content.
        interstitialAd.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Interstitial ad failed to open full screen content " +
                           "with error : " + error);
        };
    }
    #endregion

    #region rewarded
    public void loadRewarded()
    {
        if (rewardedAd != null)
        {
            rewardedAd.Destroy();
            rewardedAd = null;
        }

        var adRequest = new AdRequest();
        adRequest.Keywords.Add("unity-admob-sample");

        RewardedAd.Load(rewardedID, adRequest, (RewardedAd ad, LoadAdError error) =>
        {
            if (error != null || ad == null)
            {
                EasyUI.Toast.Toast.Show("Ad failed to load!", 2f);
                print("rewarded failed to load" + error.GetResponseInfo());
                return;
            }
            print("rewarded ad load success");
            rewardedAd = ad;
            eventsRewarded(rewardedAd);
        });

    }

    public void showRewarded(int i)
    {
        //for detecting which class is calling this function
        System.Diagnostics.StackTrace stacktrace = new System.Diagnostics.StackTrace();
        string methodName = stacktrace.GetFrame(1).GetMethod().Name;
        string className = stacktrace.GetFrame(1).GetMethod().DeclaringType.Name;
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {


            rewardedAd.Show((Reward reward) =>
            {
                print("give rewards to player!");



                //rewards to be given here
                //if (i == 1)
                //{
                //    mainMenu.adFreeCoinButton();
                //}
                //if (i == 2)
                //{
                //    mainMenu.adClickOriginalFunction();
                //}
                //if (i == 3)
                //{
                //    gameScene.respawningPlayerSame();
                //}

            });
        }
        else
        {
            loadRewarded();
            EasyUI.Toast.Toast.Show("Ad not ready Yet", 2f);
            print("rewarded ad not ready");
        }
        loadRewarded();
    }

    public void showRewardedAn()
    {
        //for detecting which class is calling this function
        System.Diagnostics.StackTrace stacktrace = new System.Diagnostics.StackTrace();
        string methodName = stacktrace.GetFrame(1).GetMethod().Name;
        string className = stacktrace.GetFrame(1).GetMethod().DeclaringType.Name;
        if (rewardedAd != null && rewardedAd.CanShowAd())
        {


            rewardedAd.Show((Reward reward) =>
            {
                print("give rewards to player!");
               // mainMenu.adFreeCoinButton();

            });
        }
        else
        {
            loadRewarded();
            EasyUI.Toast.Toast.Show("Ad not ready Yet", 2f);
            print("rewarded ad not ready");
        }
        loadRewarded();
    }


    public void eventsRewarded(RewardedAd ad)
    {
        // Raised when the ad is estimated to have earned money.
        ad.OnAdPaid += (AdValue adValue) =>
        {
            Debug.Log("Rewarded ad paid {0} {1}." +
                adValue.Value +
                adValue.CurrencyCode);
        };
        // Raised when an impression is recorded for an ad.
        ad.OnAdImpressionRecorded += () =>
        {
            Debug.Log("Rewarded ad recorded an impression.");
        };
        // Raised when a click is recorded for an ad.
        ad.OnAdClicked += () =>
        {
            Debug.Log("Rewarded ad was clicked.");
        };
        // Raised when an ad opened full screen content.
        ad.OnAdFullScreenContentOpened += () =>
        {
            Debug.Log("Rewarded ad full screen content opened.");
        };
        // Raised when the ad closed full screen content.
        ad.OnAdFullScreenContentClosed += () =>
        {
            Debug.Log("Rewarded ad full screen content closed.");
        };
        // Raised when the ad failed to open full screen content.
        ad.OnAdFullScreenContentFailed += (AdError error) =>
        {
            Debug.LogError("Rewarded ad failed to open full screen content " +
                           "with error : " + error);
        };
    }


    #endregion

}
