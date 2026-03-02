import fs from 'node:fs';
import path from 'node:path';
import { generatedRoutes } from '../src/router/elegant/routes';

type RouteMeta = {
  title?: string;
  i18nKey?: string | null;
  icon?: string;
  localIcon?: string;
  order?: number | null;
  keepAlive?: boolean | null;
  constant?: boolean | null;
  href?: string | null;
  hideInMenu?: boolean | null;
  activeMenu?: string | null;
  multiTab?: boolean | null;
  fixedIndexInTab?: number | null;
  query?: { key: string; value: string }[] | null;
};

type RouteNode = {
  name: string;
  path: string;
  component?: string;
  meta?: RouteMeta;
  children?: RouteNode[];
};

type MenuRow = {
  id: number;
  parentId: number;
  menuType: string;
  menuName: string;
  routeName: string;
  routePath: string;
  component: string | null;
  icon: string;
  iconType: string;
  status: string;
  orderNum: number;
  i18nKey: string | null;
  keepAlive: boolean;
  constant: boolean;
  href: string | null;
  hideInMenu: boolean;
  activeMenu: string | null;
  multiTab: boolean;
  fixedIndexInTab: number | null;
  query: string;
  buttons: string;
};

const routes = generatedRoutes as unknown as RouteNode[];

let idCounter = 100;

function nextId() {
  idCounter += 1;
  return idCounter;
}

function toMenuType(node: RouteNode) {
  const hasChildren = Boolean(node.children?.length);
  const component = node.component || '';
  if (hasChildren && (!component || component.startsWith('layout.'))) {
    return '1';
  }
  return '2';
}

function toMenuRow(node: RouteNode, id: number, parentId: number): MenuRow {
  const meta = node.meta || {};
  const iconType = meta.localIcon ? '2' : '1';
  const icon = meta.localIcon || meta.icon || '';

  return {
    id,
    parentId,
    menuType: toMenuType(node),
    menuName: meta.title || node.name,
    routeName: node.name,
    routePath: node.path,
    component: node.component || null,
    icon,
    iconType,
    status: '1',
    orderNum: meta.order ?? 0,
    i18nKey: meta.i18nKey ?? null,
    keepAlive: meta.keepAlive ?? false,
    constant: meta.constant ?? false,
    href: meta.href ?? null,
    hideInMenu: meta.hideInMenu ?? false,
    activeMenu: meta.activeMenu ?? null,
    multiTab: meta.multiTab ?? false,
    fixedIndexInTab: meta.fixedIndexInTab ?? null,
    query: JSON.stringify(meta.query ?? []),
    buttons: JSON.stringify([])
  };
}

const rows: MenuRow[] = [];

function walk(nodes: RouteNode[], parentId: number) {
  nodes.forEach(node => {
    const id = nextId();
    const row = toMenuRow(node, id, parentId);
    rows.push(row);

    if (node.children?.length) {
      walk(node.children, id);
    }
  });
}

walk(routes, 0);

function sqlValue(value: string | number | boolean | null) {
  if (value === null) return 'NULL';
  if (typeof value === 'number') return String(value);
  if (typeof value === 'boolean') return value ? 'true' : 'false';
  return `'${String(value).replace(/'/g, "''")}'`;
}

const header =
  'insert into menus (id, parent_id, menu_type, menu_name, route_name, route_path, component, icon, icon_type, status, order_num, i18n_key, keep_alive, constant, href, hide_in_menu, active_menu, multi_tab, fixed_index_in_tab, query, buttons) values\n';

const values = rows
  .map(
    row =>
      `(${[
        row.id,
        row.parentId,
        row.menuType,
        row.menuName,
        row.routeName,
        row.routePath,
        row.component,
        row.icon,
        row.iconType,
        row.status,
        row.orderNum,
        row.i18nKey,
        row.keepAlive,
        row.constant,
        row.href,
        row.hideInMenu,
        row.activeMenu,
        row.multiTab,
        row.fixedIndexInTab,
        row.query,
        row.buttons
      ]
        .map(sqlValue)
        .join(', ')})`
  )
  .join(',\n');

const output = `${header + values};\n`;

const outputDir = path.resolve(process.cwd(), 'src/assets/menu-sql');
const outputFile = path.join(outputDir, 'menus.sql');

fs.mkdirSync(outputDir, { recursive: true });
fs.writeFileSync(outputFile, output, 'utf8');

console.log(`Generated ${outputFile}`);
