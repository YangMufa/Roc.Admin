import { request } from '../request';

export function fetchI18nMessages(lang: App.I18n.LangType) {
  return request<Record<string, string>>({
    url: '/i18n',
    params: { lang }
  });
}

/**
 * Get I18n
 *
 * @param refreshToken Refresh token
 */
export function updateI18n(id: number, loginName: string, language: App.I18n.LangType) {
  return request<Record<string, string>>({
    url: '/i18n/updateI18n',
    method: 'post',
    data: {
      id,
      loginName,
      language,
    }
  });
}

/**
 * Update I18n
 *
 * @param refreshToken Refresh token
 */
export function getI18n(id: number, loginName: string, language: App.I18n.LangType) {
  return request<Record<string, string>>({
    url: '/i18n/getI18n',
    method: 'post',
    data: {
      id,
      loginName,
      language,
    }
  });
}
