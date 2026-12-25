// eslint-disable-next-line @typescript-eslint/triple-slash-reference -- nothing else loads this declaration
/// <reference path="./lucide-icons.d.ts" />
import type { IconNode } from 'lucide';
import ArrowLeftRight from 'lucide/dist/esm/icons/arrow-left-right.mjs';
import Ban from 'lucide/dist/esm/icons/ban.mjs';
import Bell from 'lucide/dist/esm/icons/bell.mjs';
import Boxes from 'lucide/dist/esm/icons/boxes.mjs';
import Building from 'lucide/dist/esm/icons/building.mjs';
import ChartColumn from 'lucide/dist/esm/icons/chart-column.mjs';
import Check from 'lucide/dist/esm/icons/check.mjs';
import ChevronDown from 'lucide/dist/esm/icons/chevron-down.mjs';
import ChevronLeft from 'lucide/dist/esm/icons/chevron-left.mjs';
import ChevronRight from 'lucide/dist/esm/icons/chevron-right.mjs';
import CircleCheck from 'lucide/dist/esm/icons/circle-check.mjs';
import CircleX from 'lucide/dist/esm/icons/circle-x.mjs';
import Clock from 'lucide/dist/esm/icons/clock.mjs';
import CloudOff from 'lucide/dist/esm/icons/cloud-off.mjs';
import Ellipsis from 'lucide/dist/esm/icons/ellipsis.mjs';
import Eye from 'lucide/dist/esm/icons/eye.mjs';
import EyeOff from 'lucide/dist/esm/icons/eye-off.mjs';
import FlaskConical from 'lucide/dist/esm/icons/flask-conical.mjs';
import Hammer from 'lucide/dist/esm/icons/hammer.mjs';
import Inbox from 'lucide/dist/esm/icons/inbox.mjs';
import Info from 'lucide/dist/esm/icons/info.mjs';
import KeyRound from 'lucide/dist/esm/icons/key-round.mjs';
import Languages from 'lucide/dist/esm/icons/languages.mjs';
import LayoutDashboard from 'lucide/dist/esm/icons/layout-dashboard.mjs';
import LoaderCircle from 'lucide/dist/esm/icons/loader-circle.mjs';
import Lock from 'lucide/dist/esm/icons/lock.mjs';
import LogOut from 'lucide/dist/esm/icons/log-out.mjs';
import Menu from 'lucide/dist/esm/icons/menu.mjs';
import Monitor from 'lucide/dist/esm/icons/monitor.mjs';
import Moon from 'lucide/dist/esm/icons/moon.mjs';
import RefreshCw from 'lucide/dist/esm/icons/refresh-cw.mjs';
import Search from 'lucide/dist/esm/icons/search.mjs';
import Settings from 'lucide/dist/esm/icons/settings.mjs';
import Sun from 'lucide/dist/esm/icons/sun.mjs';
import TimerOff from 'lucide/dist/esm/icons/timer-off.mjs';
import TriangleExclamationPoint from 'lucide/dist/esm/icons/triangle-exclamation-point.mjs';
import Undo2 from 'lucide/dist/esm/icons/undo-2.mjs';
import Users from 'lucide/dist/esm/icons/users.mjs';
import Webhook from 'lucide/dist/esm/icons/webhook.mjs';
import X from 'lucide/dist/esm/icons/x.mjs';

// One file per icon: the index of the package opens all 1,700 of them in every build and test run.

/** Names describe the meaning, so that a drawing can change in one place. */
export const ICONS = {
  account: Building,
  apiKey: KeyRound,
  applications: Boxes,
  cancelled: Ban,
  check: Check,
  chevronDown: ChevronDown,
  chevronLeft: ChevronLeft,
  chevronRight: ChevronRight,
  close: X,
  dashboard: LayoutDashboard,
  demonstration: FlaskConical,
  empty: Inbox,
  error: CircleX,
  expired: TimerOff,
  forbidden: Lock,
  hide: EyeOff,
  info: Info,
  language: Languages,
  loading: LoaderCircle,
  menu: Menu,
  more: Ellipsis,
  notifications: Bell,
  offline: CloudOff,
  planned: Hammer,
  refresh: RefreshCw,
  refunds: Undo2,
  reports: ChartColumn,
  search: Search,
  settings: Settings,
  show: Eye,
  signOut: LogOut,
  success: CircleCheck,
  team: Users,
  themeDark: Moon,
  themeLight: Sun,
  themeSystem: Monitor,
  transactions: ArrowLeftRight,
  waiting: Clock,
  warning: TriangleExclamationPoint,
  webhooks: Webhook,
} as const satisfies Record<string, IconNode>;

export type IconName = keyof typeof ICONS;
