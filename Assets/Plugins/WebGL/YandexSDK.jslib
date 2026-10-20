var YandexSDKLib = {
  $Ya: {
    sdk: null,
    player: null,
    gameplayWanted: false,
    gameplayRunning: false,
    adShowing: false,

    send: function (method, arg) {
      var value = arg == null ? '' : String(arg);
      if (typeof SendMessage === 'function') SendMessage('YandexSDK', method, value);
      else Module.SendMessage('YandexSDK', method, value);
    },

    getSdk: function () {
      if (window.ysdkPromise) return window.ysdkPromise;

      window.ysdkPromise = new Promise(function (resolve, reject) {
        if (typeof YaGames !== 'undefined') { resolve(); return; }
        var script = document.createElement('script');
        script.src = '/sdk.js';
        script.onload = function () { resolve(); };
        script.onerror = function () { reject(new Error('sdk.js not found')); };
        document.head.appendChild(script);
      }).then(function () { return YaGames.init(); });
      return window.ysdkPromise;
    },

    loadPlayer: function () {
      return Ya.sdk.getPlayer().then(function (player) {
        Ya.player = player;
        return player.getData(['save']);
      }).then(function (data) {
        Ya.send('JsOnCloudData', JSON.stringify({
          playerId: Ya.player.getUniqueID() || '',
          authorized: Ya.player.isAuthorized(),
          save: data && typeof data.save === 'string' ? data.save : ''
        }));
      }).catch(function (e) {
        console.warn('[YandexSDK] player data unavailable:', e);
        Ya.send('JsOnCloudFailed', e && e.message ? e.message : String(e));
      });
    },

    updateGameplay: function () {
      var api = Ya.sdk && Ya.sdk.features && Ya.sdk.features.GameplayAPI;
      if (!api) return;
      var shouldRun = Ya.gameplayWanted && !Ya.adShowing && !document.hidden;
      if (shouldRun === Ya.gameplayRunning) return;
      Ya.gameplayRunning = shouldRun;
      if (shouldRun) api.start(); else api.stop();
    },

    adOpened: function () {
      Ya.adShowing = true;
      Ya.updateGameplay();
      Ya.send('JsOnAdOpen');
    },

    adClosed: function (method, wasShown) {
      Ya.adShowing = false;
      Ya.updateGameplay();
      Ya.send(method, wasShown ? '1' : '0');
    }
  },

  YaInit: function () {
    Ya.getSdk().then(function (sdk) {
      Ya.sdk = sdk;
      document.addEventListener('visibilitychange', function () {
        Ya.updateGameplay();
        Ya.send('JsOnVisibility', document.hidden ? '0' : '1');
      });
      Ya.send('JsOnSdkReady');
      return Ya.loadPlayer();
    }).catch(function (e) {
      console.warn('[YandexSDK] SDK unavailable:', e);
      Ya.send('JsOnSdkUnavailable', e && e.message ? e.message : String(e));
    });
  },

  YaSaveCloud: function (jsonPtr, flush) {
    if (!Ya.player) return;
    var json = UTF8ToString(jsonPtr);
    Ya.player.setData({ save: json }, flush !== 0).catch(function (e) {
      console.warn('[YandexSDK] setData failed:', e);
    });
  },

  YaOpenAuthDialog: function () {
    if (!Ya.sdk) { Ya.send('JsOnAuthFailed', 'sdk not ready'); return; }
    if (Ya.player && Ya.player.isAuthorized()) { Ya.loadPlayer(); return; }
    Ya.sdk.auth.openAuthDialog().then(function () {
      return Ya.loadPlayer();
    }).catch(function (e) {
      Ya.send('JsOnAuthFailed', e && e.message ? e.message : String(e));
    });
  },

  YaGameReady: function () {
    if (Ya.sdk && Ya.sdk.features && Ya.sdk.features.LoadingAPI) Ya.sdk.features.LoadingAPI.ready();
  },

  YaGameplayStart: function () {
    Ya.gameplayWanted = true;
    Ya.updateGameplay();
  },

  YaGameplayStop: function () {
    Ya.gameplayWanted = false;
    Ya.updateGameplay();
  },

  YaShowFullscreenAd: function () {
    if (!Ya.sdk) { Ya.send('JsOnFullscreenAdClosed', '0'); return; }
    Ya.sdk.adv.showFullscreenAdv({
      callbacks: {
        onOpen: function () { Ya.adOpened(); },
        onClose: function (wasShown) { Ya.adClosed('JsOnFullscreenAdClosed', wasShown); },
        onError: function (e) {
          console.warn('[YandexSDK] fullscreen ad error:', e);
          Ya.adClosed('JsOnFullscreenAdClosed', false);
        }
      }
    });
  },

  YaShowRewardedAd: function () {
    if (!Ya.sdk) { Ya.send('JsOnRewardedAdClosed', '0'); return; }
    Ya.sdk.adv.showRewardedVideo({
      callbacks: {
        onOpen: function () { Ya.adOpened(); },
        onRewarded: function () { Ya.send('JsOnRewarded'); },
        onClose: function () { Ya.adClosed('JsOnRewardedAdClosed', true); },
        onError: function (e) {
          console.warn('[YandexSDK] rewarded ad error:', e);
          Ya.adClosed('JsOnRewardedAdClosed', false);
        }
      }
    });
  }
};

autoAddDeps(YandexSDKLib, '$Ya');
mergeInto(LibraryManager.library, YandexSDKLib);
