import type { App } from 'vue';
import { createI18n } from 'vue-i18n';
import { fetchI18nMessages } from '@/service/api';
import { useRouteStore } from '@/store/modules/route';
import { localStg } from '@/utils/storage';
import messages from './locale';

const i18n = createI18n({
  locale: localStg.get('lang') || 'zh-CN',
  fallbackLocale: localStg.get('lang') || 'zh-CN',
  messages,
  legacy: false
});

/**
 * Setup plugin i18n
 *
 * @param app
 */
export async function setupI18n(app: App) {
  await loadRemoteLocale(i18n.global.locale.value as App.I18n.LangType);
  app.use(i18n);
  const routeStore = useRouteStore();
  routeStore.updateGlobalMenusByLocale();
}

export const $t = i18n.global.t as App.I18n.$T;

export function setLocale(locale: App.I18n.LangType) {
  i18n.global.locale.value = locale;
}

export async function loadRemoteLocale(locale: App.I18n.LangType) {
  const { data, error } = await fetchI18nMessages(locale);
  if (error || !data) {
    return;
  }

  const nested = expandFlatMessages(data);
  i18n.global.mergeLocaleMessage(locale, nested);
}

function expandFlatMessages(flatMessages: Record<string, string>) {
  const result: Record<string, any> = {};

  Object.entries(flatMessages).forEach(([key, value]) => {
    const parts = key.split('.');
    let cursor = result;

    parts.forEach((part, index) => {
      if (index === parts.length - 1) {
        cursor[part] = value;
      } else {
        cursor[part] ??= {};
        cursor = cursor[part];
      }
    });
  });

  return result;
}
